using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Domain;
using SiparisLab.Infrastructure.Veritabani;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Infrastructure;

public class SayfaRepositoryTests
{
    [Fact]
    public async Task SayfaGetirAsync_istenen_dilimi_ve_toplami_dondurur()
    {
        var secenekler = new DbContextOptionsBuilder<SiparisDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var db = new SiparisDbContext(secenekler);
        var depo = new EfSiparisRepository(db);
        for (var i = 1; i <= 5; i++)
            await depo.EkleAsync(new Siparis(SahteKullanici.MusteriId, "Ali", i));
        await depo.EkleAsync(new Siparis(SahteKullanici.BaskaMusteriId, "Veli", 99m));

        var sayfa = await depo.SayfaGetirAsync(null, SahteKullanici.MusteriId, new SayfaIstegi(3, 2));

        Assert.Equal(5, sayfa.ToplamKayit);
        Assert.Equal(3, sayfa.ToplamSayfa);
        Assert.Single(sayfa.Ogeler);
    }
}
