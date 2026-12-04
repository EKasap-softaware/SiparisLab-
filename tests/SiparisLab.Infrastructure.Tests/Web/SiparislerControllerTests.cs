using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Moq;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Komutlar.SiparisIptalEt;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOde;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;
using SiparisLab.Application.Siparisler.Komutlar.SiparisSil;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Infrastructure.Veritabani.Repositories;
using SiparisLab.Tests.Ortak;
using SiparisLab.Web.Controllers;
using SiparisLab.Web.Models;

namespace SiparisLab.Infrastructure.Tests.Web;

public class SiparislerControllerTests
{
    private readonly TestVeritabani _veritabani = new();

    private SiparislerController Controller(AktifKullanici? kullanici = null, params IInterceptor[] araya)
    {
        var db = _veritabani.Baglam(araya);
        var depo = new SiparisRepository(db);
        var aktif = kullanici ?? SahteKullanici.Musteri();
        return new SiparislerController(
            new SiparisSayfasiGetirHandler(depo, aktif),
            new SiparisOlusturHandler(depo, db, aktif, new SiparisOlusturValidator()),
            new SiparisOdeHandler(depo, db, aktif),
            new SiparisIptalEtHandler(depo, db, aktif),
            new SiparisSilHandler(depo, db, aktif))
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    // Başka biri aynı siparişi değiştirmiş gibi davranır.
    private class CakismaYarat : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData veri, InterceptionResult<int> sonuc, CancellationToken ct = default)
            => throw new DbUpdateConcurrencyException();
    }

    [Fact]
    public async Task Index_istenen_sayfayi_gorunume_verir()
    {
        for (var i = 1; i <= 11; i++)
            await _veritabani.SiparisEkleAsync(tutar: i);

        var sonuc = Assert.IsType<ViewResult>(await Controller().Index(null, 2, default));

        var sayfa = Assert.IsType<Sayfa<SiparisSatiriViewModel>>(sonuc.Model);
        Assert.Equal(2, sayfa.No);
        Assert.Equal(2, sayfa.ToplamSayfa);
        Assert.Single(sayfa.Ogeler);
    }

    [Fact]
    public async Task Gecerli_form_siparisi_acar_ve_listeye_yonlendirir()
    {
        var sonuc = await Controller().Olustur(new SiparisOlusturViewModel { Tutar = 25m }, default);

        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(sonuc).ActionName);
        await using var db = _veritabani.Baglam();
        Assert.Single(await db.Siparisler.ToListAsync());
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
        var siparis = await _veritabani.SiparisEkleAsync(hazirla: s => s.IptalEt());
        var controller = Controller();

        await controller.Sil(siparis.Id, null, default);

        Assert.NotNull(controller.TempData["Hata"]);
        await using var db = _veritabani.Baglam();
        Assert.Single(await db.Siparisler.ToListAsync());
    }

    [Fact]
    public async Task Eszamanli_degisiklikte_uyari_gosterilir()
    {
        var siparis = await _veritabani.SiparisEkleAsync();
        var controller = Controller(araya: new CakismaYarat());

        await controller.Ode(siparis.Id, null, default);

        Assert.Contains("başka bir işlem", (string)controller.TempData["Hata"]!);
    }
}
