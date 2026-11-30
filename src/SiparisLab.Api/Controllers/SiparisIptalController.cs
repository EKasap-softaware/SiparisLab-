// src/SiparisLab.Api/Controllers/SiparisIptalController.cs
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api.Controllers;

[ApiController]
[Route("api/siparisler")]
public class SiparisIptalController : ControllerBase
{
    private readonly SiparisIptalServisi _servis;

    public SiparisIptalController(SiparisIptalServisi servis)
    {
        _servis = servis;
    }

    [HttpPost("{id:guid}/iptal")]
    public async Task<IActionResult> IptalEt(Guid id, CancellationToken ct)
        => await _servis.IptalEtAsync(id, ct) ? NoContent() : NotFound();
}
