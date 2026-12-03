using Microsoft.EntityFrameworkCore;
using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Domain;
using SiparisLab.Infrastructure.Mesajlasma;
using SiparisLab.Infrastructure.Veritabani;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Infrastructure;

public class OutboxTests
{
    private readonly string _veritabani = Guid.NewGuid().ToString();
    private readonly Mock<ISiparisOlayYayinlayici> _yayinlayici = new();

    private SiparisDbContext Baglam()
        => new(new DbContextOptionsBuilder<SiparisDbContext>().UseInMemoryDatabase(_veritabani).Options);

    private static SiparisOlusturuldu Olay(Siparis s) => new(s.Id, s.MusteriAdi, s.Tutar, s.OlusturmaTarihi);

    private async Task<Siparis> SiparisVeOlayYaz()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 10m);
        await using var db = Baglam();
        new EfOlayKutusu(db).Ekle(Olay(siparis));
        await new EfSiparisRepository(db).EkleAsync(siparis);
        return siparis;
    }

    [Fact]
    public async Task Kutuya_konan_olay_kaydedilene_kadar_veritabaninda_yoktur()
    {
        await using var db = Baglam();
        new EfOlayKutusu(db).Ekle(Olay(new Siparis(SahteKullanici.MusteriId, "Ali", 10m)));

        await using var okuma = Baglam();
        Assert.Empty(await okuma.OutboxMesajlari.ToListAsync());
    }

    [Fact]
    public async Task Siparis_ve_olayi_birlikte_yazilir()
    {
        await SiparisVeOlayYaz();

        await using var db = Baglam();
        Assert.Single(await db.Siparisler.ToListAsync());
        Assert.Null(Assert.Single(await db.OutboxMesajlari.ToListAsync()).GonderilmeTarihi);
    }

    [Fact]
    public async Task Bekleyen_olay_bir_kez_gonderilir_ve_isaretlenir()
    {
        var siparis = await SiparisVeOlayYaz();

        await using (var db = Baglam())
            Assert.Equal(1, await new OutboxGonderimi(db, _yayinlayici.Object).BekleyenleriGonderAsync());
        await using (var db = Baglam())
            Assert.Equal(0, await new OutboxGonderimi(db, _yayinlayici.Object).BekleyenleriGonderAsync());

        _yayinlayici.Verify(y => y.YayinlaAsync(
            It.Is<SiparisOlusturuldu>(o => o.SiparisId == siparis.Id), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Yayin_basarisizsa_olay_beklemeye_devam_eder()
    {
        await SiparisVeOlayYaz();
        _yayinlayici
            .Setup(y => y.YayinlaAsync(It.IsAny<SiparisOlusturuldu>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("rabbit kapalı"));

        await using (var db = Baglam())
            Assert.Equal(0, await new OutboxGonderimi(db, _yayinlayici.Object).BekleyenleriGonderAsync());

        await using var okuma = Baglam();
        var mesaj = Assert.Single(await okuma.OutboxMesajlari.ToListAsync());
        Assert.Null(mesaj.GonderilmeTarihi);
        Assert.Equal(1, mesaj.DenemeSayisi);
        Assert.Contains("rabbit kapalı", mesaj.SonHata);
    }

    [Fact]
    public async Task Islenen_mesaj_kaydi_isaretleneni_hatirlar()
    {
        await using (var db = Baglam())
        {
            var kayit = new EfIslenenMesajKaydi(db);
            Assert.False(await kayit.IslendiMiAsync("m1:Eposta"));
            await kayit.IsaretleAsync("m1:Eposta");
        }

        await using var okuma = Baglam();
        Assert.True(await new EfIslenenMesajKaydi(okuma).IslendiMiAsync("m1:Eposta"));
    }
}
