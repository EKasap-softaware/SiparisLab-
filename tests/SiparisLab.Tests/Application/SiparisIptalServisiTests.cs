using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Application;

public class SiparisIptalServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();

    private SiparisIptalServisi Servis(IAktifKullanici? kullanici = null)
        => new(_okuyucu.Object, _yazici.Object, kullanici ?? SahteKullanici.Musteri());

    private Siparis OkuyucuDondurur(string sahipId)
    {
        var siparis = new Siparis(sahipId, "Ali", 50m);
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);
        return siparis;
    }

    [Fact]
    public async Task Olmayan_siparis_iptal_edilemez()
    {
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Siparis?)null);

        var sonuc = await Servis().IptalEtAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.False(sonuc);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Yeni_siparis_iptal_edilir_ve_kaydedilir()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.MusteriId);

        var sonuc = await Servis().IptalEtAsync(siparis.Id, CancellationToken.None);

        Assert.True(sonuc);
        Assert.Equal(SiparisDurumu.Iptal, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Odenmis_siparis_iptal_edilemez_ve_kaydedilmez()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.MusteriId);
        siparis.Ode();

        await Assert.ThrowsAsync<DomainHatasi>(() => Servis().IptalEtAsync(siparis.Id, CancellationToken.None));

        Assert.Equal(SiparisDurumu.Odendi, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Musteri_baskasinin_siparisini_iptal_edemez()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.BaskaMusteriId);

        var sonuc = await Servis().IptalEtAsync(siparis.Id, CancellationToken.None);

        Assert.False(sonuc);
        Assert.Equal(SiparisDurumu.Yeni, siparis.Durum);
        _yazici.Verify(y => y.KaydetAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
