// tests/SiparisLab.Tests/SiparisOdemeServisiTests.cs
using Moq;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class SiparisOdemeServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();
    private readonly SiparisOdemeServisi _servis;

    public SiparisOdemeServisiTests()
    {
        _servis = new SiparisOdemeServisi(_okuyucu.Object, _yazici.Object);
    }

    [Fact]
    public async Task Olmayan_siparis_odenemez()
    {
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Siparis?)null);

        var sonuc = await _servis.OdeAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(sonuc);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Var_olan_siparis_odenir_ve_kaydedilir()
    {
        var siparis = new Siparis("Ali", 50m);
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);

        var sonuc = await _servis.OdeAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        Assert.Equal(SiparisDurumu.Odendi, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}