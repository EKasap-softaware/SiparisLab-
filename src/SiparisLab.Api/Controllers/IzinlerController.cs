using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Izinler;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Api.Controllers;

// Personel kendi iznini ister ve görür; yönetici hepsini görür, onaylar ya da reddeder.
[Authorize]
[ApiController]
[Route("api/izinler")]
[Produces("application/json")]
public class IzinlerController : ControllerBase
{
    private readonly IzinService _izinler;

    public IzinlerController(IzinService izinler)
    {
        _izinler = izinler;
    }

    // GET /api/izinler?durum=Bekliyor
    [HttpGet]
    [ProducesResponseType<List<IzinDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele([FromQuery] IzinDurumu? durum, CancellationToken ct)
        => Ok(await _izinler.ListeleAsync(durum, ct));

    // POST /api/izinler  { "baslangic": "2026-07-01", "bitis": "2026-07-05", "aciklama": "..." }
    [HttpPost]
    [Authorize(Roles = Roller.Personel)]
    [ProducesResponseType<IzinDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Olustur(IzinTalebiIstegi istek, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await _izinler.TalepOlusturAsync(istek, ct));

    [HttpPost("{id:guid}/onayla")]
    [Authorize(Roles = Roller.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Onayla(Guid id, CancellationToken ct)
        => await _izinler.OnaylaAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("{id:guid}/reddet")]
    [Authorize(Roles = Roller.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reddet(Guid id, CancellationToken ct)
        => await _izinler.ReddetAsync(id, ct) ? NoContent() : NotFound();
}
