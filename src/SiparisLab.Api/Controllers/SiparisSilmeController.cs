// src/SiparisLab.Api/Controllers/SiparisSilmeController.cs
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api.Controllers;

// Silme ayrı bir controller: var olan SiparislerController'ı değiştirmeden yeni davranış eklenir.
// DomainHatasi (Yeni sipariş silinemez) -> DomainHatasiIsleyici 400 döner,
// DbUpdateConcurrencyException (xmin) -> EszamanlilikHatasiIsleyici 409 döner.
// Admin değilse YetkiHatasi -> YetkiHatasiIsleyici 403 döner (kural servis içinde).
// [Authorize]: geçerli JWT olmadan gelen istek buraya hiç girmez, 401 döner.
[Authorize]
[ApiController]
[Route("api/siparisler")]
[Produces("application/json")]
public class SiparisSilmeController : ControllerBase
{
    private readonly SiparisSilmeServisi _servis;

    public SiparisSilmeController(SiparisSilmeServisi servis)
    {
        _servis = servis;
    }

    // DELETE /api/siparisler/{id}
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]   // admin değilse
    public async Task<IActionResult> Sil(Guid id, CancellationToken ct)
        => await _servis.SilAsync(id, ct) ? NoContent() : NotFound();
}
