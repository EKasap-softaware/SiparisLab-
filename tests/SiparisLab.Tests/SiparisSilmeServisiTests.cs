// tests/SiparisLab.Tests/SiparisSilmeServisiTests.cs
using Moq;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class SiparisSilmeServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();
    private readonly SiparisSilmeServisi _servis;

    public SiparisSilmeServisiTests()
    {
        _servis = new SiparisSilmeServisi(_okuyucu.Object, _yazici.Object);
    }

    private void OkuyucuDondurur(Siparis siparis)
        => _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);

    [Fact]
    public async Task Olmayan_siparis_silinemez()
    {
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Siparis?)null);

        var sonuc = await _servis.SilAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(sonuc);
        _yazici.Verify(y => y.SilAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Iptal_edilmis_siparis_silinir()
    {
        var siparis = new Siparis("Ali", 50m);
        siparis.IptalEt();
        OkuyucuDondurur(siparis);

        var sonuc = await _servis.SilAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        _yazici.Verify(y => y.SilAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Yeni_siparis_silinemez_ve_silinmez()
    {
        var siparis = new Siparis("Ali", 50m);
        OkuyucuDondurur(siparis);

        await Assert.ThrowsAsync<DomainHatasi>(() => _servis.SilAsync(siparis.Id, CancellationToken.None));

        _yazici.Verify(y => y.SilAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Odenmis_siparis_silinir()
    {
        var siparis = new Siparis("Ali", 50m);
        siparis.Ode();
        OkuyucuDondurur(siparis);

        var sonuc = await _servis.SilAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        _yazici.Verify(y => y.SilAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
    }
}
