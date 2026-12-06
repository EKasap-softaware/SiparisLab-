using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Sohbet;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

[Authorize]
public class SohbetController : Controller
{
    private readonly SohbetService _sohbet;
    private readonly ILogger<SohbetController> _log;

    public SohbetController(SohbetService sohbet, ILogger<SohbetController> log)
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

    // "Hafızam" paneli: asistanın senin hakkında tuttuğu notlar.
    [HttpGet]
    public async Task<IActionResult> Notlar(CancellationToken ct)
    {
        try
        {
            return Json(await _sohbet.NotlariListeleAsync(ct));
        }
        catch (HafizaErisimHatasi ex)
        {
            _log.LogError(ex, "Hafıza okunamadı.");
            return StatusCode(503);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NotSil(string id, CancellationToken ct)
    {
        try
        {
            return await _sohbet.NotSilAsync(id, ct) ? NoContent() : NotFound();
        }
        catch (HafizaErisimHatasi ex)
        {
            _log.LogError(ex, "Not silinemedi.");
            return StatusCode(503);
        }
    }

    // Notları ve sohbet geçmişini siler.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Temizle(CancellationToken ct)
    {
        try
        {
            await _sohbet.HafizayiTemizleAsync(ct);
            return NoContent();
        }
        catch (HafizaErisimHatasi ex)
        {
            _log.LogError(ex, "Hafıza temizlenemedi.");
            return StatusCode(503);
        }
    }
}
