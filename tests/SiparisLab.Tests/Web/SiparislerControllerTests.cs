using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;
using SiparisLab.Web.Controllers;
using SiparisLab.Web.Models;

namespace SiparisLab.Tests.Web;

public class SiparislerControllerTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISiparisYazici> _yazici = new();

    private SiparislerController Controller(IAktifKullanici? kullanici = null)
    {
        var k = kullanici ?? SahteKullanici.Musteri();
        return new SiparislerController(
            new SiparisSorguServisi(_okuyucu.Object, k),
            new SiparisServisi(_yazici.Object, Mock.Of<IOlayKutusu>(), k),
            new SiparisOdemeServisi(_okuyucu.Object, _yazici.Object, k),
            new SiparisIptalServisi(_okuyucu.Object, _yazici.Object, k),
            new SiparisSilmeServisi(_okuyucu.Object, _yazici.Object, k))
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    private Siparis KayitliSiparis()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali Veli", 10m);
        _okuyucu.Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>())).ReturnsAsync(siparis);
        return siparis;
    }

    [Fact]
    public async Task Index_istenen_sayfayi_gorunume_verir()
    {
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali Veli", 10m);
        _okuyucu
            .Setup(o => o.SayfaGetirAsync((SiparisDurumu?)null, SahteKullanici.MusteriId, new SayfaIstegi(2, 10), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<Siparis>([siparis], 2, 10, 11));

        var sonuc = Assert.IsType<ViewResult>(await Controller().Index(null, 2, default));

        var sayfa = Assert.IsType<Sayfa<SiparisSatiriViewModel>>(sonuc.Model);
        Assert.Equal(2, sayfa.No);
        Assert.Equal(2, sayfa.ToplamSayfa);
        Assert.Equal(siparis.Id, Assert.Single(sayfa.Ogeler).Id);
    }

    [Fact]
    public async Task Gecerli_form_siparisi_acar_ve_listeye_yonlendirir()
    {
        var sonuc = await Controller().Olustur(new SiparisOlusturViewModel { Tutar = 25m }, default);

        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(sonuc).ActionName);
        _yazici.Verify(y => y.EkleAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Domain_hatasi_formun_ustunde_gosterilir()
    {
        var controller = Controller();

        var sonuc = await controller.Olustur(new SiparisOlusturViewModel { Tutar = -1m }, default);

        Assert.IsType<ViewResult>(sonuc);
        Assert.False(controller.ModelState.IsValid);
    }

    [Fact]
    public async Task Olmayan_siparis_odenirse_hata_mesaji_yazilir_ve_filtre_korunur()
    {
        var controller = Controller();

        var sonuc = Assert.IsType<RedirectToActionResult>(await controller.Ode(Guid.NewGuid(), SiparisDurumu.Yeni, default));

        Assert.Equal("Sipariş bulunamadı.", controller.TempData["Hata"]);
        Assert.Equal(SiparisDurumu.Yeni, sonuc.RouteValues!["durum"]);
    }

    [Fact]
    public async Task Musteri_silmeye_calisirsa_yetki_hatasi_gosterilir()
    {
        var siparis = KayitliSiparis();
        var controller = Controller();

        await controller.Sil(siparis.Id, null, default);

        Assert.NotNull(controller.TempData["Hata"]);
        _yazici.Verify(y => y.SilAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Eszamanli_degisiklikte_uyari_gosterilir()
    {
        var siparis = KayitliSiparis();
        _yazici.Setup(y => y.KaydetAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateConcurrencyException());
        var controller = Controller();

        await controller.Ode(siparis.Id, null, default);

        Assert.Contains("başka bir işlem", (string)controller.TempData["Hata"]!);
    }
}
