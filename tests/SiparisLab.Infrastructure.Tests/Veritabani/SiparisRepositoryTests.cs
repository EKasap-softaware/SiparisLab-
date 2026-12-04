using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Domain.Siparisler.Olaylar;
using SiparisLab.Infrastructure.Veritabani.Repositories;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Infrastructure.Tests.Veritabani;

// Repository ve DbContext: bellek içi veritabanıyla.
public class SiparisRepositoryTests
{
    private readonly TestVeritabani _veritabani = new();

    private SiparisRepository Depo() => new(_veritabani.Baglam());

    [Fact]
    public async Task Siparis_kaydedilirken_olay_outbox_a_yazilir()
    {
        await using var db = _veritabani.Baglam();
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 100m);
        new SiparisRepository(db).Ekle(siparis);

        await db.SaveChangesAsync();
        await db.SaveChangesAsync();   // ikinci kayıt aynı olayı tekrar yazmaz

        var mesaj = Assert.Single(await db.OutboxMesajlari.ToListAsync());
        Assert.Null(mesaj.GonderilmeTarihi);
        Assert.Equal(siparis.Id, JsonSerializer.Deserialize<SiparisOlusturuldu>(mesaj.Icerik)!.SiparisId);
        Assert.Empty(siparis.Olaylar);
    }

    [Fact]
    public async Task Listele_musteriye_gore_filtreler_null_hepsini_getirir()
    {
        await _veritabani.SiparisEkleAsync();
        await _veritabani.SiparisEkleAsync(SahteKullanici.BaskaMusteriId);

        Assert.Single(await Depo().ListeleAsync(SahteKullanici.MusteriId, null));
        Assert.Equal(2, (await Depo().ListeleAsync(null, null)).Count);
    }

    [Fact]
    public async Task Listele_duruma_gore_filtreler_ve_en_yeniyi_basa_koyar()
    {
        await _veritabani.SiparisEkleAsync(tutar: 1m);
        await Task.Delay(20);
        await _veritabani.SiparisEkleAsync(tutar: 2m);
        await _veritabani.SiparisEkleAsync(tutar: 3m, hazirla: s => s.Ode());

        var yeniler = await Depo().ListeleAsync(null, SiparisDurumu.Yeni);

        Assert.Equal([2m, 1m], yeniler.Select(s => s.Tutar));
    }

    [Fact]
    public async Task Sayfa_istenen_dilimi_ve_toplami_dondurur()
    {
        for (var i = 1; i <= 5; i++)
            await _veritabani.SiparisEkleAsync(tutar: i);
        await _veritabani.SiparisEkleAsync(SahteKullanici.BaskaMusteriId);

        var sayfa = await Depo().SayfaGetirAsync(SahteKullanici.MusteriId, null, new SayfaIstegi(3, 2));

        Assert.Equal(5, sayfa.ToplamKayit);
        Assert.Single(sayfa.Ogeler);
    }
}
