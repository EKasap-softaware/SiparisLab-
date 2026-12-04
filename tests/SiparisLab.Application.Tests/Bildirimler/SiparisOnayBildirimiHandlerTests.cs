using Microsoft.Extensions.Logging.Abstractions;
using SiparisLab.Application.Bildirimler.OlayIsleyiciler;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Tests.Bildirimler;

public class SiparisOnayBildirimiHandlerTests
{
    private const string Anahtar = "m1:bildirim";

    private readonly Mock<IBildirimGonderici> _gonderici = new();
    private readonly Mock<IIslenenMesajKaydi> _islenenler = new();

    private SiparisOnayBildirimiHandler Handler()
        => new(_gonderici.Object, _islenenler.Object,
            new YenidenDenemeAyarlari { DenemeSayisi = 3, Bekleme = TimeSpan.Zero },
            NullLogger<SiparisOnayBildirimiHandler>.Instance);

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

        await Handler().IsleAsync("m1", olay);

        _gonderici.Verify(g => g.GonderAsync(
            It.Is<Bildirim>(b => b.SiparisId == olay.SiparisId && b.MusteriId == Sahte.MusteriId),
            It.IsAny<CancellationToken>()), Times.Once);
        IsaretlemeSayisi(Times.Once());
    }

    [Fact]
    public async Task Daha_once_islenen_mesaj_tekrarlanmaz()
    {
        _islenenler.Setup(i => i.IslendiMiAsync(Anahtar, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Handler().IsleAsync("m1", Olay());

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

        await Handler().IsleAsync("m1", Olay());

        GondermeSayisi(Times.Exactly(3));
        IsaretlemeSayisi(Times.Once());
    }

    [Fact]
    public async Task Surekli_hata_ucuncu_denemeden_sonra_disari_firlatilir_ve_isaretlenmez()
    {
        _gonderici.Setup(g => g.GonderAsync(It.IsAny<Bildirim>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("veritabanı yok"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => Handler().IsleAsync("m1", Olay()));

        GondermeSayisi(Times.Exactly(3));
        IsaretlemeSayisi(Times.Never());
    }

    [Fact]
    public async Task Musteri_kimligi_olmayan_eski_mesaj_bildirim_gondermez()
    {
        await Handler().IsleAsync("m1", Olay(musteriId: null));

        GondermeSayisi(Times.Never());
        IsaretlemeSayisi(Times.Once());
    }
}
