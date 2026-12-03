using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

[Authorize]
public class SohbetController : Controller
{
    private readonly SiparisliSohbetServisi _sohbet;
    private readonly ILogger<SohbetController> _log;

    public SohbetController(SiparisliSohbetServisi sohbet, ILogger<SohbetController> log)
    {
        _sohbet = sohbet;
        _log = log;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sor([FromBody] SohbetIstegi istek, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { cevap = "Mesaj boş olamaz ve en fazla 500 karakter olabilir." });

        try
        {
            var cevap = await _sohbet.SorAsync(istek.Mesaj, ct);
            return Json(new { cevap });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException or HafizaErisimHatasi)
        {
            _log.LogError(ex, "Sohbet asistanına ulaşılamadı.");
            return StatusCode(503, new { cevap = "Asistana şu an ulaşılamıyor. Biraz sonra tekrar dene." });
        }
    }
}
