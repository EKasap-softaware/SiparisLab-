using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SiparisLab.Application.Departmanlar;
using SiparisLab.Application.Personeller;
using SiparisLab.Domain.Ortak;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class PersonellerController : Controller
{
    private readonly PersonelService _personeller;
    private readonly DepartmanService _departmanlar;

    public PersonellerController(PersonelService personeller, DepartmanService departmanlar)
    {
        _personeller = personeller;
        _departmanlar = departmanlar;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _personeller.ListeleAsync(ct));

    [HttpGet]
    public Task<IActionResult> Olustur(CancellationToken ct) => FormAsync(new PersonelOlusturViewModel(), ct);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Olustur(PersonelOlusturViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return await FormAsync(model, ct);

        try
        {
            await _personeller.OlusturAsync(new PersonelOlusturIstegi(
                model.AdSoyad, model.Eposta, model.Sifre, model.DepartmanId!.Value, model.Unvan, model.IseGirisTarihi!.Value), ct);
            TempData["Mesaj"] = $"{model.AdSoyad} eklendi.";
            return RedirectToAction(nameof(Index));
        }
        catch (DomainHatasi hata)
        {
            ModelState.AddModelError(string.Empty, hata.Message);
            return await FormAsync(model, ct);
        }
    }

    // Departman açılır listesi form her gösterildiğinde yeniden doldurulmalı.
    private async Task<IActionResult> FormAsync(PersonelOlusturViewModel model, CancellationToken ct)
    {
        var departmanlar = await _departmanlar.ListeleAsync(ct);
        ViewData["Departmanlar"] = new SelectList(departmanlar, "Id", "Ad", model.DepartmanId);
        return View(nameof(Olustur), model);
    }
}
