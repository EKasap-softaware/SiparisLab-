// tests/SiparisLab.Tests/SiparisIptalServisiTests.cs
using Moq;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class SiparisIptalServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();
    private readonly SiparisIptalServisi _servis;

    public SiparisIptalServisiTests()
    {
        _servis = new SiparisIptalServisi(_okuyucu.Object, _yazici.Object);
    }

    [Fact]
    public async Task Olmayan_siparis_iptal_edilemez()
    {
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Siparis?)null);

        var sonuc = await _servis.IptalEtAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(sonuc);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Yeni_siparis_iptal_edilir_ve_kaydedilir()
    {
        var siparis = new Siparis("Ali", 50m);
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);

        var sonuc = await _servis.IptalEtAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        Assert.Equal(SiparisDurumu.Iptal, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Odenmis_siparis_iptal_edilemez_ve_kaydedilmez()
    {
        var siparis = new Siparis("Ali", 50m);
        siparis.Ode();
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);

        await Assert.ThrowsAsync<DomainHatasi>(() => _servis.IptalEtAsync(siparis.Id, CancellationToken.None));

        Assert.Equal(SiparisDurumu.Odendi, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
