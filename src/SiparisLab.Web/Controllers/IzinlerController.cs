using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Izinler;
using SiparisLab.Domain.Ortak;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

// Aynı liste iki rol için: personel kendi taleplerini, yönetici herkesinkini görür (ayrım IzinService'te).
[Authorize(Roles = Roller.Admin + "," + Roller.Personel)]
public class IzinlerController : Controller
{
    private readonly IzinService _izinler;

    public IzinlerController(IzinService izinler)
    {
        _izinler = izinler;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _izinler.ListeleAsync(ct: ct));

    [HttpGet]
    [Authorize(Roles = Roller.Personel)]
    public IActionResult Olustur() => View(new IzinTalebiViewModel());

    [HttpPost]
    [Authorize(Roles = Roller.Personel)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(IzinTalebiViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _izinler.TalepOlusturAsync(
                new IzinTalebiIstegi(model.Baslangic!.Value, model.Bitis!.Value, model.Aciklama), ct);
            TempData["Mesaj"] = "İzin talebin gönderildi.";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception hata) when (hata is DomainHatasi or YetkiHatasi)
        {
            ModelState.AddModelError(string.Empty, hata.Message);
            return View(model);
        }
    }

    [HttpPost]
    [Authorize(Roles = Roller.Admin)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla(Guid id, CancellationToken ct)
        => SonuclandirAsync(() => _izinler.OnaylaAsync(id, ct), "İzin onaylandı.");

    [HttpPost]
    [Authorize(Roles = Roller.Admin)]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet(Guid id, CancellationToken ct)
        => SonuclandirAsync(() => _izinler.ReddetAsync(id, ct), "İzin reddedildi.");

    private async Task<IActionResult> SonuclandirAsync(Func<Task<bool>> islem, string basariMesaji)
    {
        try
        {
            if (await islem())
                TempData["Mesaj"] = basariMesaji;
            else
                TempData["Hata"] = "İzin talebi bulunamadı.";
        }
        catch (Exception hata) when (hata is DomainHatasi or YetkiHatasi)
        {
            TempData["Hata"] = hata.Message;
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Hata"] = "Talep başka bir işlem tarafından değiştirildi. Listeyi yenileyip tekrar dene.";
        }

        return RedirectToAction(nameof(Index));
    }
}
