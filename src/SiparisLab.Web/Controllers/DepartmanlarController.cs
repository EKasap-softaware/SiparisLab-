using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Departmanlar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Web.Controllers;

[Authorize(Roles = Roller.Admin)]
public class DepartmanlarController : Controller
{
    private readonly DepartmanService _departmanlar;

    public DepartmanlarController(DepartmanService departmanlar)
    {
        _departmanlar = departmanlar;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _departmanlar.ListeleAsync(ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(string? ad, CancellationToken ct)
    {
        try
        {
            var departman = await _departmanlar.OlusturAsync(new DepartmanOlusturIstegi(ad ?? ""), ct);
            TempData["Mesaj"] = $"{departman.Ad} departmanı eklendi.";
        }
        catch (DomainHatasi hata)
        {
            TempData["Hata"] = hata.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
