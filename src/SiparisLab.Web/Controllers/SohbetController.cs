using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;
using SiparisLab.Web.Models;

namespace SiparisLab.Web.Controllers;

[Authorize]
public class SohbetController : Controller
{
    private readonly ISohbetAsistani _asistan;
    private readonly IAktifKullanici _kullanici;
    private readonly ILogger<SohbetController> _log;

    public SohbetController(ISohbetAsistani asistan, IAktifKullanici kullanici, ILogger<SohbetController> log)
    {
        _asistan = asistan;
        _kullanici = kullanici;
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
            // Oturum kimliği tarayıcıdan alınmaz: herkes yalnızca kendi sohbet geçmişini görür.
            var cevap = await _asistan.SorAsync(istek.Mesaj, _kullanici.Id!, ct);
            return Json(new { cevap });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or KeyNotFoundException)
        {
            _log.LogError(ex, "Sohbet asistanına ulaşılamadı.");
            return StatusCode(503, new { cevap = "Asistana şu an ulaşılamıyor. Biraz sonra tekrar dene." });
        }
    }
}
