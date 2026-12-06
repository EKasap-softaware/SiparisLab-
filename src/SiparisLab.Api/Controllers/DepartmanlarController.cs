using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Departmanlar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Api.Controllers;

// Yalnızca yönetici.
[Authorize(Roles = Roller.Admin)]
[ApiController]
[Route("api/departmanlar")]
[Produces("application/json")]
public class DepartmanlarController : ControllerBase
{
    private readonly DepartmanService _departmanlar;

    public DepartmanlarController(DepartmanService departmanlar)
    {
        _departmanlar = departmanlar;
    }

    [HttpGet]
    [ProducesResponseType<List<DepartmanDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele(CancellationToken ct)
        => Ok(await _departmanlar.ListeleAsync(ct));

    [HttpPost]
    [ProducesResponseType<DepartmanDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Olustur(DepartmanOlusturIstegi istek, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, await _departmanlar.OlusturAsync(istek, ct));
}
