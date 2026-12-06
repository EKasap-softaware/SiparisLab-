using Microsoft.Extensions.Logging.Abstractions;
using SiparisLab.Application.Bildirimler;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Tests.Bildirimler;

public class OlayBildirimServiceTests
{
    private const string Anahtar = "m1:bildirim";

    private readonly Mock<IBildirimGonderici> _gonderici = new();
    private readonly Mock<IIslenenMesajKaydi> _islenenler = new();

    private OlayBildirimService Servis()
        => new(_gonderici.Object, _islenenler.Object,
            new YenidenDenemeAyarlari { DenemeSayisi = 3, Bekleme = TimeSpan.Zero },
            NullLogger<OlayBildirimService>.Instance);

    private static SiparisOlusturuldu Olay(string? musteriId = Sahte.MusteriId)
        => new(Guid.NewGuid(), "Ali", 10m, DateTime.UtcNow, musteriId);

    private void GondermeSayisi(Times kac)
        => _gonderici.Verify(g => g.GonderAsync(It.IsAny<Bildirim>(), It.IsAny<CancellationToken>()), kac);

    private void IsaretlemeSayisi(Times kac)
        => _islenenler.Verify(i => i.IsaretleAsync(Anahtar, It.IsAny<CancellationToken>()), kac);

    [Fact]
    public async Task Mesaj_gelince_bildirim_gonderilir_ve_isaretlenir()
    {
        var olay = Olay();

        await Servis().SiparisOlusturulduAsync("m1", olay);

        _gonderici.Verify(g => g.GonderAsync(
            It.Is<Bildirim>(b => b.SiparisId == olay.SiparisId && b.AliciId == Sahte.MusteriId),
            It.IsAny<CancellationToken>()), Times.Once);
        IsaretlemeSayisi(Times.Once());
    }

    [Fact]
    public async Task Daha_once_islenen_mesaj_tekrarlanmaz()
    {
        _islenenler.Setup(i => i.IslendiMiAsync(Anahtar, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Servis().SiparisOlusturulduAsync("m1", Olay());

        GondermeSayisi(Times.Never());
        IsaretlemeSayisi(Times.Never());
    }

    [Fact]
    public async Task Gecici_hata_tekrar_denenir()
    {
        _gonderici.SetupSequence(g => g.GonderAsync(It.IsAny<Bildirim>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("geçici"))
            .ThrowsAsync(new InvalidOperationException("geçici"))
            .Returns(Task.CompletedTask);

        await Servis().SiparisOlusturulduAsync("m1", Olay());

        GondermeSayisi(Times.Exactly(3));
        IsaretlemeSayisi(Times.Once());
    }

    [Fact]
    public async Task Surekli_hata_ucuncu_denemeden_sonra_disari_firlatilir_ve_isaretlenmez()
    {
        _gonderici.Setup(g => g.GonderAsync(It.IsAny<Bildirim>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("veritabanı yok"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => Servis().SiparisOlusturulduAsync("m1", Olay()));

        GondermeSayisi(Times.Exactly(3));
        IsaretlemeSayisi(Times.Never());
    }

    [Fact]
    public async Task Musteri_kimligi_olmayan_eski_mesaj_bildirim_gondermez()
    {
        await Servis().SiparisOlusturulduAsync("m1", Olay(musteriId: null));

        GondermeSayisi(Times.Never());
        IsaretlemeSayisi(Times.Once());
    }

    // ---- izin sonucu

    private static IzinSonuclandi IzinOlayi(bool onay)
        => new(Guid.NewGuid(), "k1", onay, new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 5));

    [Theory]
    [InlineData(true, "onaylandı")]
    [InlineData(false, "reddedildi")]
    public async Task Sonuc_personele_bildirilir(bool onay, string sozcuk)
    {
        var olay = IzinOlayi(onay);

        await Servis().IzinSonuclandiAsync("m1", olay);

        _gonderici.Verify(g => g.GonderAsync(
            It.Is<Bildirim>(b => b.AliciId == "k1" && b.IzinTalebiId == olay.IzinId && b.Metin.Contains(sozcuk)),
            It.IsAny<CancellationToken>()), Times.Once);
        _islenenler.Verify(i => i.IsaretleAsync("m1:bildirim", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Islenmis_izin_mesaji_tekrarlanmaz()
    {
        _islenenler.Setup(i => i.IslendiMiAsync("m1:bildirim", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Servis().IzinSonuclandiAsync("m1", IzinOlayi(true));

        _gonderici.Verify(g => g.GonderAsync(It.IsAny<Bildirim>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
