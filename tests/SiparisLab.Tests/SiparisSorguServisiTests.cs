using Moq;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class SiparisSorguServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly SiparisSorguServisi _servis;

    public SiparisSorguServisiTests()
    {
        _servis = new SiparisSorguServisi(_okuyucu.Object);
    }
    [Fact]
    public async Task Getir_okuyucudan_gelen_siparisi_doner()
    {
        var siparis = new Siparis("Ali", 10m);
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);
        var sonuc = await _servis.GetirAsync(siparis.Id);
        Assert.Same(siparis, sonuc);
    }
    [Fact]
    public async Task Listele_durum_filtresini_okuyucuya_iletir()
    {
        _okuyucu
            .Setup(o => o.ListeleAsync(SiparisDurumu.Odendi, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Siparis> { new("Ali", 10m) });

        var sonuc = await _servis.ListeleAsync(SiparisDurumu.Odendi);

        Assert.Single(sonuc);
        _okuyucu.Verify(o => o.ListeleAsync(SiparisDurumu.Odendi, It.IsAny<CancellationToken>()), Times.Once);
    }
}