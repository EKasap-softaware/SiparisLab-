using Microsoft.EntityFrameworkCore;
using Moq;
using SiparisLab.Domain.Siparisler.Olaylar;
using SiparisLab.Infrastructure.Mesajlasma;
using SiparisLab.Infrastructure.Veritabani;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Infrastructure.Tests.Mesajlasma;

public class OutboxTests
{
    private readonly TestVeritabani _veritabani = new();
    private readonly Mock<RabbitMqOlayYayinlayici> _yayinlayici = new(new RabbitMqAyarlari());   // bağlantı kurmaz

    private async Task<SiparisOlusturuldu> BekleyenMesajYazAsync()
    {
        var olay = new SiparisOlusturuldu(Guid.NewGuid(), "Ali", 10m, DateTime.UtcNow, SahteKullanici.MusteriId);
        await using var db = _veritabani.Baglam();
        db.OutboxMesajlari.Add(OutboxMesaji.Olustur(olay));
        await db.SaveChangesAsync();
        return olay;
    }

    private async Task<int> GonderAsync()
    {
        await using var db = _veritabani.Baglam();
        return await new OutboxGonderimi(db, _yayinlayici.Object).BekleyenleriGonderAsync();
    }

    [Fact]
    public async Task Bekleyen_mesaj_bir_kez_gonderilir_ve_isaretlenir()
    {
        var olay = await BekleyenMesajYazAsync();

        Assert.Equal(1, await GonderAsync());
        Assert.Equal(0, await GonderAsync());

        _yayinlayici.Verify(y => y.YayinlaAsync(
            It.Is<SiparisOlusturuldu>(o => o == olay), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Yayin_basarisizsa_mesaj_beklemeye_devam_eder()
    {
        await BekleyenMesajYazAsync();
        _yayinlayici
            .Setup(y => y.YayinlaAsync(It.IsAny<SiparisOlusturuldu>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("rabbit kapalı"));

        Assert.Equal(0, await GonderAsync());

        await using var db = _veritabani.Baglam();
        var mesaj = Assert.Single(await db.OutboxMesajlari.ToListAsync());
        Assert.Null(mesaj.GonderilmeTarihi);
        Assert.Equal(1, mesaj.DenemeSayisi);
        Assert.Contains("rabbit kapalı", mesaj.SonHata);
    }
}
