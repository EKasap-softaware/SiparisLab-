using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Web.Controllers;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Tests.Controllers;

// Saf unit test: veritabanı yok. Servisin altındaki arayüzler Moq ile taklit edilir.
public class SiparislerControllerTests
{
    private readonly Mock<ISiparisRepository> _depo = new();
    private readonly Mock<IUnitOfWork> _kayit = new();
    private readonly Mock<IAktifKullanici> _kullanici = new();
    private readonly Siparis _siparis = new("musteri-1", "Ali Veli", 10m);

    public SiparislerControllerTests()
    {
        _kullanici.Setup(k => k.GirisYapmisId()).Returns("musteri-1");
        _kullanici.Setup(k => k.AdSoyad).Returns("Ali Veli");
        _kullanici.Setup(k => k.Id).Returns("musteri-1");
        _depo.Setup(d => d.BulAsync(_siparis.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_siparis);
    }

    private SiparislerController Controller()
    {
        return new SiparislerController(new SiparisService(_depo.Object, _kayit.Object, _kullanici.Object))
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task Index_istenen_sayfayi_gorunume_verir()
    {
        var istek = new SayfaIstegi(2);
        _depo.Setup(d => d.SayfaGetirAsync("musteri-1", null, istek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<Siparis>([_siparis], 2, 10, 11));

        var sonuc = Assert.IsType<ViewResult>(await Controller().Index(null, 2, default));

        var sayfa = Assert.IsType<Sayfa<SiparisSatiriViewModel>>(sonuc.Model);
        Assert.Equal(2, sayfa.No);
        Assert.Equal(2, sayfa.ToplamSayfa);
        Assert.Equal(_siparis.Id, Assert.Single(sayfa.Ogeler).Id);
    }

    [Fact]
    public async Task Gecerli_form_siparisi_acar_ve_listeye_yonlendirir()
    {
        var sonuc = await Controller().Olustur(new SiparisOlusturViewModel { Tutar = 25m }, default);

        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(sonuc).ActionName);
        _depo.Verify(d => d.Ekle(It.Is<Siparis>(s => s.Tutar == 25m)), Times.Once);
        _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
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
        _siparis.IptalEt();
        var controller = Controller();

        await controller.Sil(_siparis.Id, null, default);

        Assert.NotNull(controller.TempData["Hata"]);
        _depo.Verify(d => d.Sil(It.IsAny<Siparis>()), Times.Never);
    }

    [Fact]
    public async Task Eszamanli_degisiklikte_uyari_gosterilir()
    {
        _kayit.Setup(k => k.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new DbUpdateConcurrencyException());
        var controller = Controller();

        await controller.Ode(_siparis.Id, null, default);

        Assert.Contains("başka bir işlem", (string)controller.TempData["Hata"]!);
    }
}
