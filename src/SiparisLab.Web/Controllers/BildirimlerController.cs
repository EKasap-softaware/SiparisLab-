using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Bildirimler.Sorgular.BildirimleriListele;

namespace SiparisLab.Web.Controllers;

[Authorize]
public class BildirimlerController : Controller
{
    private readonly BildirimleriListeleHandler _listele;

    public BildirimlerController(BildirimleriListeleHandler listele)
    {
        _listele = listele;
    }

    // GET /Bildirimler
    public async Task<IActionResult> Index(CancellationToken ct)
        => View(await _listele.IsleAsync(new BildirimleriListeleSorgusu(), ct));
}
