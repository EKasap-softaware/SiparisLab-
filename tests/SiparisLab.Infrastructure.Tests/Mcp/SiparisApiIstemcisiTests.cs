using System.Net;
using ModelContextProtocol;
using SiparisLab.Mcp.Istemci;

namespace SiparisLab.Infrastructure.Tests.Mcp;

public class SiparisApiIstemcisiTests
{
    private const string BirSiparis =
        """[{"id":"11111111-1111-1111-1111-111111111111","musteriAdi":"Ali Veli","tutar":149.90,"durum":"Yeni","olusturmaTarihi":"2026-12-01T10:00:00Z"}]""";

    private readonly SahteApi _api = new() { SiparislerJson = BirSiparis };

    private SiparisApiIstemcisi Istemci(string eposta = "ali@ornek.test", string sifre = "deneme")
        => new(new HttpClient(_api) { BaseAddress = new Uri("http://localhost:5213") },
            new McpAyarlari { Eposta = eposta, Sifre = sifre });

    [Fact]
    public async Task Once_giris_yapar_sonra_siparisleri_tokenla_ister()
    {
        var siparisler = await Istemci().SiparisleriGetirAsync();

        Assert.Equal(149.90m, Assert.Single(siparisler).Tutar);
        Assert.Equal(("/api/hesap/giris", null), _api.Istekler[0]);
        Assert.Equal(("/api/siparisler", "token-1"), _api.Istekler[1]);
    }

    [Fact]
    public async Task Ikinci_istekte_yeniden_giris_yapmaz()
    {
        var istemci = Istemci();

        await istemci.SiparisleriGetirAsync();
        await istemci.SiparisleriGetirAsync();

        Assert.Single(_api.Istekler, i => i.Yol == "/api/hesap/giris");
    }

    [Fact]
    public async Task Token_reddedilirse_bir_kez_yeniden_giris_yapar()
    {
        _api.IlkSiparisIstegiReddedilsin = true;

        var siparisler = await Istemci().SiparisleriGetirAsync();

        Assert.Single(siparisler);
        Assert.Equal("token-2", _api.Istekler[^1].Token);
    }

    [Fact]
    public async Task Durum_filtresi_adrese_eklenir()
    {
        await Istemci().SiparisleriGetirAsync("Odendi");

        Assert.Equal("/api/siparisler?durum=Odendi", _api.Istekler[^1].Yol);
    }

    [Fact]
    public async Task Gecersiz_durum_istek_atilmadan_reddedilir()
    {
        await Assert.ThrowsAsync<McpException>(() => Istemci().SiparisleriGetirAsync("Yok&x=1"));

        Assert.Empty(_api.Istekler);
    }

    [Fact]
    public async Task Giris_bilgisi_yoksa_istek_atilmaz()
    {
        var hata = await Assert.ThrowsAsync<McpException>(() => Istemci(sifre: "").SiparisleriGetirAsync());

        Assert.Contains("SIPARISLAB_SIFRE", hata.Message);
        Assert.Empty(_api.Istekler);
    }

    [Fact]
    public async Task Giris_basarisizsa_hata_mesajinda_sifre_gecmez()
    {
        _api.GirisKodu = HttpStatusCode.Unauthorized;

        var hata = await Assert.ThrowsAsync<McpException>(() => Istemci(sifre: "cok-gizli-deger").SiparisleriGetirAsync());

        Assert.DoesNotContain("cok-gizli-deger", hata.Message);
    }
}
