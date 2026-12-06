using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Domain.Ortak;
using SiparisLab.Infrastructure.Kimlik;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

// Kayıt, giriş, çıkış. Oturum bir cookie'de tutulur: Identity şifreli (Data Protection) bir cookie yazar,
// tarayıcı her istekte onu geri yollar, sunucu çözüp HttpContext.User'ı doldurur.
public class HesapController : Controller
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SignInManager<Kullanici> _giris;

    public HesapController(UserManager<Kullanici> kullanicilar, SignInManager<Kullanici> giris)
    {
        _kullanicilar = kullanicilar;
        _giris = giris;
    }

    // GET /Hesap/Giris?returnUrl=/Siparisler
    // returnUrl: korumalı bir sayfaya girmeye çalışıp buraya yönlendirilen kişi, girişten sonra oraya döner.
    [HttpGet]
    [AllowAnonymous]
    public IActionResult Giris(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Siparisler");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new GirisViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Giris(GirisViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
            return View(model);

        // UserName = e-posta (kayıtta öyle yazıyoruz). lockoutOnFailure: 5 hatalı denemede hesap 5 dk kilitlenir.
        var sonuc = await _giris.PasswordSignInAsync(model.Eposta, model.Sifre, model.BeniHatirla, lockoutOnFailure: true);

        if (sonuc.Succeeded)
            return GuvenliYonlendir(returnUrl);

        // "E-posta yok" ile "şifre yanlış" aynı mesaj: hangi e-postanın kayıtlı olduğu sızmasın.
        ModelState.AddModelError(string.Empty, sonuc.IsLockedOut
            ? "Çok fazla hatalı deneme yapıldı. Birkaç dakika sonra tekrar dene."
            : "E-posta ya da şifre hatalı.");
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Kayit()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Siparisler");

        return View(new KayitViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Kayit(KayitViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var kullanici = new Kullanici { UserName = model.Eposta, Email = model.Eposta, AdSoyad = model.AdSoyad.Trim() };

        // CreateAsync şifreyi hash'ler (düz metin asla saklanmaz) ve şifre kurallarını uygular.
        var sonuc = await _kullanicilar.CreateAsync(kullanici, model.Sifre);
        if (!sonuc.Succeeded)
        {
            // UserName = e-posta olduğu için "kullanıcı adı alınmış" ve "e-posta alınmış" aynı cümleye düşer; bir kez göster.
            foreach (var mesaj in sonuc.Errors.Select(e => e.Description).Distinct())
                ModelState.AddModelError(string.Empty, mesaj);   // TurkceKimlikHatalari'ndan
            return View(model);
        }

        // Kayıt olan herkes müşteridir; admin yalnızca tohum verisiyle gelir.
        await _kullanicilar.AddToRoleAsync(kullanici, Roller.Musteri);
        await _giris.SignInAsync(kullanici, isPersistent: false);

        TempData["Mesaj"] = $"Hoş geldin {kullanici.AdSoyad}, hesabın oluşturuldu.";
        return RedirectToAction("Index", "Siparisler");
    }

    // Çıkış POST: GET olsaydı başka bir site <img src="/Hesap/Cikis"> ile kullanıcıyı habersiz çıkarabilirdi.
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cikis()
    {
        await _giris.SignOutAsync();   // cookie silinir
        return RedirectToAction(nameof(Giris));
    }

    // Giriş yapmış ama yetkisi olmayan kişi ([Authorize(Roles=...)] reddedince) buraya gelir.
    [HttpGet]
    public IActionResult ErisimYok() => View();

    // Açık yönlendirme (open redirect) saldırısına karşı: returnUrl yalnızca kendi sitemizin bir adresi olabilir.
    // Aksi halde /Hesap/Giris?returnUrl=https://kotu-site.com bağlantısı giriş yapanı oraya yollardı.
    private IActionResult GuvenliYonlendir(string? returnUrl)
        => Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Siparisler");
}
