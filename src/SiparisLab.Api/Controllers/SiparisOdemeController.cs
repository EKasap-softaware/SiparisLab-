// src/SiparisLab.Api/Controllers/SiparisOdemeController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api.Controllers;

// [Authorize]: geçerli JWT olmadan gelen istek buraya hiç girmez, 401 döner.
[Authorize]
[ApiController]
[Route("api/siparisler")]
[Produces("application/json")]
public class SiparisOdemeController : ControllerBase
{
    private readonly SiparisOdemeServisi _servis;

    public SiparisOdemeController(SiparisOdemeServisi servis)
    {
        _servis = servis;
    }

    // POST /api/siparisler/{id}/ode : durum değiştiren bir eylem, o yüzden PUT/PATCH değil POST
    [HttpPost("{id:guid}/ode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Ode(Guid id, CancellationToken ct)
        => await _servis.OdeAsync(id, ct) ? NoContent() : NotFound();
}
