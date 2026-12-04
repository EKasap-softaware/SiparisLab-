using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisSayfasiGetirHandlerTests
{
    [Fact]
    public async Task Sayfa_bilgisi_korunur_ve_ogeler_dto_olur()
    {
        var depo = new Mock<ISiparisRepository>();
        var istek = new SayfaIstegi(3, 2);
        depo.Setup(d => d.SayfaGetirAsync(Sahte.MusteriId, null, istek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<Siparis>([Sahte.Siparis(tutar: 7m)], 3, 2, 5));

        var sayfa = await new SiparisSayfasiGetirHandler(depo.Object, Sahte.Musteri().Object)
            .IsleAsync(new SiparisSayfasiGetirSorgusu(null, istek));

        Assert.Equal(5, sayfa.ToplamKayit);
        Assert.Equal(3, sayfa.ToplamSayfa);
        Assert.Equal(7m, Assert.Single(sayfa.Ogeler).Tutar);
    }
}
