using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Api.Controllers;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Siparisler.Komutlar.SiparisIptalEt;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOde;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;
using SiparisLab.Application.Siparisler.Komutlar.SiparisSil;
using SiparisLab.Application.Siparisler.Sorgular.SiparisGetir;
using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Api.Tests.Controllers;

// Controller'ın işi: handler'ı çağırıp sonucu doğru HTTP cevabına çevirmek. Handler'ların altı taklit edilir.
public class SiparislerControllerTests
{
    private readonly Mock<ISiparisRepository> _depo = new();
    private readonly Mock<IUnitOfWork> _kayit = new();
    private readonly Mock<IAktifKullanici> _kullanici = new();
    private readonly Siparis _siparis = new("musteri-1", "Ali Veli", 25m);

    public SiparislerControllerTests()
    {
        _kullanici.Setup(k => k.GirisYapmisId()).Returns("musteri-1");
        _kullanici.Setup(k => k.AdSoyad).Returns("Ali Veli");
        _kullanici.Setup(k => k.Yonetebilir(It.IsAny<Siparis>())).Returns(true);
        _depo.Setup(d => d.BulAsync(_siparis.Id, It.IsAny<CancellationToken>())).ReturnsAsync(_siparis);
    }

    private SiparislerController Controller()
    {
        var (depo, kayit, kim) = (_depo.Object, _kayit.Object, _kullanici.Object);
        return new SiparislerController(
            new SiparisOlusturHandler(depo, kayit, kim, new SiparisOlusturValidator()),
            new SiparisGetirHandler(depo, kim),
            new SiparisleriListeleHandler(depo, kim),
            new SiparisSayfasiGetirHandler(depo, kim),
            new SiparisOdeHandler(depo, kayit, kim),
            new SiparisIptalEtHandler(depo, kayit, kim),
            new SiparisSilHandler(depo, kayit, kim))
        {
            ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
        };
    }

    [Fact]
    public async Task Olustur_201_ve_yeni_siparisin_adresini_doner()
    {
        var sonuc = Assert.IsType<CreatedAtActionResult>(await Controller().Olustur(new SiparisOlusturKomutu(25m), default));

        var dto = Assert.IsType<SiparisDto>(sonuc.Value);
        Assert.Equal(nameof(SiparislerController.Getir), sonuc.ActionName);
        Assert.Equal(dto.Id, sonuc.RouteValues!["id"]);
    }

    [Fact]
    public async Task Getir_siparis_varsa_200_yoksa_404_doner()
    {
        var bulunan = Assert.IsType<OkObjectResult>(await Controller().Getir(_siparis.Id, default));

        Assert.Equal(_siparis.Id, Assert.IsType<SiparisDto>(bulunan.Value).Id);
        Assert.IsType<NotFoundResult>(await Controller().Getir(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Parametresiz_listede_tum_kayitlar_istenir()
    {
        _depo.Setup(d => d.ListeleAsync("musteri-1", null, It.IsAny<CancellationToken>())).ReturnsAsync([_siparis]);

        var sonuc = Assert.IsType<OkObjectResult>(await Controller().Listele(null, null, null, default));

        Assert.Single(Assert.IsType<List<SiparisDto>>(sonuc.Value));
    }

    [Fact]
    public async Task Sayfali_listede_toplam_sayi_basliga_yazilir()
    {
        _depo.Setup(d => d.SayfaGetirAsync("musteri-1", null, new SayfaIstegi(2, 5), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<Siparis>([_siparis], 2, 5, 6));
        var controller = Controller();

        Assert.IsType<OkObjectResult>(await controller.Listele(null, 2, 5, default));

        Assert.Equal("6", controller.Response.Headers["X-Toplam-Kayit"]);
    }

    [Fact]
    public async Task Ode_basariliysa_204_siparis_yoksa_404_doner()
    {
        Assert.IsType<NoContentResult>(await Controller().Ode(_siparis.Id, default));
        Assert.IsType<NotFoundResult>(await Controller().Ode(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task IptalEt_basariliysa_204_siparis_yoksa_404_doner()
    {
        Assert.IsType<NoContentResult>(await Controller().IptalEt(_siparis.Id, default));
        Assert.IsType<NotFoundResult>(await Controller().IptalEt(Guid.NewGuid(), default));
    }

    [Fact]
    public async Task Sil_admin_icin_204_doner()
    {
        _kullanici.Setup(k => k.AdminMi).Returns(true);
        _siparis.Ode();

        Assert.IsType<NoContentResult>(await Controller().Sil(_siparis.Id, default));
    }

    // Hata, controller'da yakalanmaz: HataYakalayici 403'e çevirir.
    [Fact]
    public async Task Sil_musteri_icin_yetki_hatasini_yukari_birakir()
        => await Assert.ThrowsAsync<YetkiHatasi>(() => Controller().Sil(_siparis.Id, default));
}
