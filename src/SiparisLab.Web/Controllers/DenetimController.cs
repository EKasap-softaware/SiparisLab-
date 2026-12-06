using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Denetim;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Web.Controllers;

// Denetim kaydı: kim, ne zaman, neyi değiştirdi. Yalnızca yönetici görür (kural DenetimService'te de var).
[Authorize(Roles = Roller.Admin)]
public class DenetimController : Controller
{
    private readonly DenetimService _denetim;

    public DenetimController(DenetimService denetim)
    {
        _denetim = denetim;
    }

    // GET /Denetim?sayfa=2
    public async Task<IActionResult> Index(int sayfa = 1, CancellationToken ct = default)
        => View(await _denetim.SayfaGetirAsync(new SayfaIstegi(sayfa, 20), ct));
}
