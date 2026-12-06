using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Ozet;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

public class HomeController : Controller
{
    private readonly OzetService _ozet;

    public HomeController(OzetService ozet)
    {
        _ozet = ozet;
    }

    // Ana sayfa: giriş yapan herkes kendi yetkisi kadar özet görür (yönetici hepsini).
    [Authorize]
    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _ozet.GetirAsync(ct: ct));

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
