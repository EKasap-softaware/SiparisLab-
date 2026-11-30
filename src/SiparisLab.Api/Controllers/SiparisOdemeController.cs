using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;

namespace SiparisLab.Api.Controllers
{
    [ApiController]
    [Route("api/siparisler")]
    public class SiparisOdemeController : ControllerBase
    {
        private readonly SiparisOdemeServisi _servis;
        public SiparisOdemeController(SiparisOdemeServisi servis)
        {
            _servis = servis;
        }
        [HttpPost("{id:guid}/ode")]

        public async Task<IActionResult> Ode(Guid id, CancellationToken ct)
        => await _servis.OdeAsync(id, ct) ? NoContent() : NotFound();
    }
}
