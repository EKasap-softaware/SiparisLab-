using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Bildirimler;

namespace SiparisLab.Web.Controllers;

[Authorize]
public class BildirimlerController : Controller
{
    private readonly BildirimService _bildirimler;

    public BildirimlerController(BildirimService bildirimler)
    {
        _bildirimler = bildirimler;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _bildirimler.ListeleAsync(ct: ct));
}
