using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Personeller;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Api.Controllers;

public record PersonelOlusturYaniti(Guid Id);

// Yalnızca yönetici.
[Authorize(Roles = Roller.Admin)]
[ApiController]
[Route("api/personeller")]
[Produces("application/json")]
public class PersonellerController : ControllerBase
{
    private readonly PersonelService _personeller;

    public PersonellerController(PersonelService personeller)
    {
        _personeller = personeller;
    }

    [HttpGet]
    [ProducesResponseType<List<PersonelDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele(CancellationToken ct)
        => Ok(await _personeller.ListeleAsync(ct));

    // Giriş hesabı (Personel rolü) ve personel kaydı birlikte açılır.
    [HttpPost]
    [ProducesResponseType<PersonelOlusturYaniti>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Olustur(PersonelOlusturIstegi istek, CancellationToken ct)
        => StatusCode(StatusCodes.Status201Created, new PersonelOlusturYaniti(await _personeller.OlusturAsync(istek, ct)));
}
