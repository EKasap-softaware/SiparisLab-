using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Infrastructure.Bildirimler;
using SiparisLab.Infrastructure.Veritabani.Repositories;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Infrastructure.Tests.Bildirimler;

public class SiteIciBildirimTests
{
    private readonly TestVeritabani _veritabani = new();

    [Fact]
    public async Task Liste_yalnizca_o_musterinin_bildirimlerini_dondurur()
    {
        var benim = await _veritabani.SiparisEkleAsync();
        var baskasinin = await _veritabani.SiparisEkleAsync(SahteKullanici.BaskaMusteriId);
        var servis = new SiteIciBildirimGonderici(_veritabani.Baglam());
        await servis.GonderAsync(new Bildirim(SahteKullanici.MusteriId, benim.Id, "benim"));
        await servis.GonderAsync(new Bildirim(SahteKullanici.BaskaMusteriId, baskasinin.Id, "başkasının"));

        var liste = await new BildirimRepository(_veritabani.Baglam()).ListeleAsync(SahteKullanici.MusteriId, 50);

        Assert.Equal("benim", Assert.Single(liste).Metin);
    }

    [Fact]
    public async Task Ayni_siparise_ikinci_bildirim_yazilmaz()
    {
        var siparis = await _veritabani.SiparisEkleAsync();
        await using var db = _veritabani.Baglam();
        var servis = new SiteIciBildirimGonderici(db);

        await servis.GonderAsync(new Bildirim(SahteKullanici.MusteriId, siparis.Id, "ilk"));
        await servis.GonderAsync(new Bildirim(SahteKullanici.MusteriId, siparis.Id, "tekrar"));

        Assert.Equal(1, await db.Bildirimler.CountAsync());
    }

    [Fact]
    public async Task Siparis_yoksa_bildirim_yazilmaz()
    {
        await using var db = _veritabani.Baglam();

        await new SiteIciBildirimGonderici(db).GonderAsync(new Bildirim(SahteKullanici.MusteriId, Guid.NewGuid(), "sahipsiz"));

        Assert.Equal(0, await db.Bildirimler.CountAsync());
    }
}
