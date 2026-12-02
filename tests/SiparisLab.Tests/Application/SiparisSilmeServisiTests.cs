using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Application;

public class SiparisSilmeServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();
    private readonly SiparisSilmeServisi _servis;

    // Silme yalnızca admin'in işi; aşağıdaki testler admin olarak çalışır.
    public SiparisSilmeServisiTests()
    {
        _servis = new SiparisSilmeServisi(_okuyucu.Object, _yazici.Object, SahteKullanici.Admin());
    }

    [Fact]
    public async Task Musteri_siparis_silemez()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 50m);
        siparis.IptalEt();
        OkuyucuDondurur(siparis);
        var musteriServisi = new SiparisSilmeServisi(_okuyucu.Object, _yazici.Object, SahteKullanici.Musteri());

        // Kendi siparişi bile olsa: silme yetkisi rolle ilgili, sahiplikle değil.
        await Assert.ThrowsAsync<YetkiHatasi>(() => musteriServisi.SilAsync(siparis.Id, CancellationToken.None));

        _yazici.Verify(y => y.SilAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Never);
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
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 50m);
        siparis.IptalEt();
        OkuyucuDondurur(siparis);

        var sonuc = await _servis.SilAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        _yazici.Verify(y => y.SilAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Yeni_siparis_silinemez_ve_silinmez()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 50m);
        OkuyucuDondurur(siparis);

        await Assert.ThrowsAsync<DomainHatasi>(() => _servis.SilAsync(siparis.Id, CancellationToken.None));

        _yazici.Verify(y => y.SilAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Odenmis_siparis_silinir()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 50m);
        siparis.Ode();
        OkuyucuDondurur(siparis);

        var sonuc = await _servis.SilAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        _yazici.Verify(y => y.SilAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
    }
}
