using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SiparisLab.Domain.Ortak;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Api.IntegrationTests.Siparisler;

// Api gerçekten ayağa kalkar, istekler HTTP üzerinden gider; yalnızca veritabanı bellek içidir.
public class SiparislerEndpointTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _fabrika;

    public SiparislerEndpointTests()
    {
        var veritabani = Guid.NewGuid().ToString();
        _fabrika = new WebApplicationFactory<Program>().WithWebHostBuilder(host =>
        {
            host.UseEnvironment("Testing");
            host.UseSetting("ConnectionStrings:Siparis", "Host=kullanilmiyor");
            host.UseSetting("Jwt:Anahtar", new string('x', 64));
            host.ConfigureServices(s =>
            {
                s.RemoveAll<DbContextOptions<SiparisDbContext>>();
                s.RemoveAll<IDbContextOptionsConfiguration<SiparisDbContext>>();
                s.AddDbContext<SiparisDbContext>(o => o.UseInMemoryDatabase(veritabani));
            });
        });
    }

    private HttpClient Istemci(string kullaniciId = "musteri-1", string rol = Roller.Musteri)
    {
        var istemci = _fabrika.CreateClient();
        var uretici = _fabrika.Services.GetRequiredService<TokenUretici>();
        var (token, _) = uretici.Uret(new Kullanici { Id = kullaniciId, AdSoyad = "Ali Veli" }, [rol]);
        istemci.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return istemci;
    }

    private static async Task<string> SiparisAcAsync(HttpClient istemci)
    {
        var yanit = await istemci.PostAsJsonAsync("/api/siparisler", new { tutar = 25 });
        Assert.Equal(HttpStatusCode.Created, yanit.StatusCode);
        return (await yanit.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()!;
    }

    [Fact]
    public async Task Token_olmadan_401_doner()
        => Assert.Equal(HttpStatusCode.Unauthorized, (await _fabrika.CreateClient().GetAsync("/api/siparisler")).StatusCode);

    [Fact]
    public async Task Siparis_acilir_listelenir_ve_odenir()
    {
        var istemci = Istemci();

        var id = await SiparisAcAsync(istemci);
        var liste = await istemci.GetFromJsonAsync<JsonElement>("/api/siparisler");
        var odeme = await istemci.PostAsync($"/api/siparisler/{id}/ode", null);
        var siparis = await istemci.GetFromJsonAsync<JsonElement>($"/api/siparisler/{id}");

        Assert.Equal(1, liste.GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, odeme.StatusCode);
        Assert.Equal("Odendi", siparis.GetProperty("durum").GetString());
    }

    [Fact]
    public async Task Kural_ihlali_400_yetkisiz_silme_403_baskasinin_siparisi_404()
    {
        var istemci = Istemci();
        var id = await SiparisAcAsync(istemci);

        var gecersiz = await istemci.PostAsJsonAsync("/api/siparisler", new { tutar = -1 });
        var silme = await istemci.DeleteAsync($"/api/siparisler/{id}");
        var baskasi = await Istemci("musteri-2").GetAsync($"/api/siparisler/{id}");

        Assert.Equal(HttpStatusCode.BadRequest, gecersiz.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, silme.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, baskasi.StatusCode);
    }

    public void Dispose() => _fabrika.Dispose();
}
