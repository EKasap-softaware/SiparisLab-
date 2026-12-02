// src/SiparisLab.Api/Controllers/SiparisIptalController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api.Controllers;

// [Authorize]: geçerli JWT olmadan gelen istek buraya hiç girmez, 401 döner.
[Authorize]
[ApiController]
[Route("api/siparisler")]
[Produces("application/json")]
public class SiparisIptalController : ControllerBase
{
    private readonly SiparisIptalServisi _servis;

    public SiparisIptalController(SiparisIptalServisi servis)
    {
        _servis = servis;
    }

    // POST /api/siparisler/{id}/iptal
    [HttpPost("{id:guid}/iptal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> IptalEt(Guid id, CancellationToken ct)
        => await _servis.IptalEtAsync(id, ct) ? NoContent() : NotFound();
}
