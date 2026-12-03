using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

// MVC controller: Api'deki controller'larla AYNI servisleri (use case'leri) kullanıyor, sadece JSON yerine HTML döndürüyor.
// [Authorize]: giriş yapmamış kişi bu controller'ın hiçbir sayfasına giremez, /Hesap/Giris'e yönlendirilir.
// Kimin hangi siparişi görebileceği ise servislerde (müşteri kendininkini, admin hepsini).
[Authorize]
public class SiparislerController : Controller
{
    private readonly SiparisSorguServisi _sorgu;
    private readonly SiparisServisi _olusturma;
    private readonly SiparisOdemeServisi _odeme;
    private readonly SiparisIptalServisi _iptal;
    private readonly SiparisSilmeServisi _silme;

    public SiparislerController(
        SiparisSorguServisi sorgu,
        SiparisServisi olusturma,
        SiparisOdemeServisi odeme,
        SiparisIptalServisi iptal,
        SiparisSilmeServisi silme)
    {
        _sorgu = sorgu;
        _olusturma = olusturma;
        _odeme = odeme;
        _iptal = iptal;
        _silme = silme;
    }

    // GET /Siparisler  veya  /Siparisler?durum=Odendi&sayfa=2
    public async Task<IActionResult> Index(SiparisDurumu? durum, int sayfa = 1, CancellationToken ct = default)
    {
        var sonuc = await _sorgu.SayfaGetirAsync(durum, new SayfaIstegi(sayfa), ct);

        var satirlar = sonuc.Ogeler
            .Select(s => new SiparisSatiriViewModel(s.Id, s.MusteriAdi, s.Tutar, s.Durum, s.OlusturmaTarihi))
            .ToList();

        ViewData["SeciliDurum"] = durum;
        return View(new Sayfa<SiparisSatiriViewModel>(satirlar, sonuc.No, sonuc.Boyut, sonuc.ToplamKayit));
    }

    // GET /Siparisler/Olustur → boş formu göster
    [HttpGet]
    public IActionResult Olustur()
    {
        return View(new SiparisOlusturViewModel());
    }

    // POST /Siparisler/Olustur → formu kaydet
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(SiparisOlusturViewModel model, CancellationToken ct)
    {
        // 1) Biçim kontrolü: [Required], [StringLength] sonuçları ModelState'te
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            // 2) Use case: Domain kuralları burada çalışır; sipariş ve olayı (outbox) birlikte kaydedilir
            var siparis = await _olusturma.SiparisOlusturAsync(model.Tutar!.Value, ct);

            // 3) PRG: kaydettikten sonra yönlendir, F5 siparişi tekrar oluşturamasın
            TempData["Mesaj"] = $"{siparis.MusteriAdi} için sipariş oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainHatasi hata)
        {
            // İş kuralı ihlali: 400 sayfası yerine hatayı formun üstünde göster
            ModelState.AddModelError(string.Empty, hata.Message);
            return View(model);
        }
    }

    // POST /Siparisler/Ode/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Ode(Guid id, SiparisDurumu? durum, CancellationToken ct)
        => DurumDegistirAsync(() => _odeme.OdeAsync(id, ct), "Sipariş ödendi.", durum);

    // POST /Siparisler/IptalEt/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> IptalEt(Guid id, SiparisDurumu? durum, CancellationToken ct)
        => DurumDegistirAsync(() => _iptal.IptalEtAsync(id, ct), "Sipariş iptal edildi.", durum);

    // POST /Siparisler/Sil/{id}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Sil(Guid id, SiparisDurumu? durum, CancellationToken ct)
        => DurumDegistirAsync(() => _silme.SilAsync(id, ct), "Sipariş silindi.", durum);

    // Öde ve İptal'in ortak kısmı: işlemi çalıştır, sonucu TempData'ya yaz, listeye geri dön.
    // Api'de bu işi DomainHatasiIsleyici (400) ve EszamanlilikHatasiIsleyici (409) yapıyordu.
    private async Task<IActionResult> DurumDegistirAsync(Func<Task<bool>> islem, string basariMesaji, SiparisDurumu? durum)
    {
        try
        {
            var bulundu = await islem();
            if (bulundu)
                TempData["Mesaj"] = basariMesaji;
            else
                TempData["Hata"] = "Sipariş bulunamadı.";
        }
        catch (DomainHatasi hata)
        {
            TempData["Hata"] = hata.Message;
        }
        catch (YetkiHatasi hata)   // Api'deki 403 karşılığı (ör. müşteri silmeye çalıştı)
        {
            TempData["Hata"] = hata.Message;
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Hata"] = "Sipariş başka bir işlem tarafından değiştirildi. Listeyi yenileyip tekrar dene.";
        }

        // Kullanıcının seçtiği filtre kaybolmasın
        return RedirectToAction(nameof(Index), new { durum });
    }
}
