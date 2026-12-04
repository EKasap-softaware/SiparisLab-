using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisleriListeleHandlerTests
{
    private readonly Mock<ISiparisRepository> _depo = new();

    public SiparisleriListeleHandlerTests()
        => _depo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), It.IsAny<SiparisDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([Sahte.Siparis(tutar: 5m)]);

    [Fact]
    public async Task Musteri_icin_yalnizca_kendi_siparisleri_istenir()
    {
        var sonuc = await new SiparisleriListeleHandler(_depo.Object, Sahte.Musteri().Object)
            .IsleAsync(new SiparisleriListeleSorgusu(SiparisDurumu.Yeni));

        Assert.Equal(5m, Assert.Single(sonuc).Tutar);
        _depo.Verify(d => d.ListeleAsync(Sahte.MusteriId, SiparisDurumu.Yeni, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Admin_icin_butun_siparisler_istenir()
    {
        await new SiparisleriListeleHandler(_depo.Object, Sahte.Admin().Object).IsleAsync(new SiparisleriListeleSorgusu());

        _depo.Verify(d => d.ListeleAsync(null, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_listeleyemez()
    {
        var handler = new SiparisleriListeleHandler(_depo.Object, Sahte.GirisYapmamis().Object);

        await Assert.ThrowsAsync<YetkiHatasi>(() => handler.IsleAsync(new SiparisleriListeleSorgusu()));

        _depo.VerifyNoOtherCalls();
    }
}
