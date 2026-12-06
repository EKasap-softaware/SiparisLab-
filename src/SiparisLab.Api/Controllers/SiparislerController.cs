using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Api.Controllers;

// Siparişle ilgili bütün uç noktalar. [Authorize]: geçerli JWT olmadan gelen istek 401 alır.
// DomainHatasi -> 400, YetkiHatasi -> 403, eşzamanlı değişiklik -> 409 (Middleware/HataYakalayici).
[Authorize]
[ApiController]
[Route("api/siparisler")]
[Produces("application/json")]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
public class SiparislerController : ControllerBase
{
    private readonly SiparisService _siparisler;

    public SiparislerController(SiparisService siparisler)
    {
        _siparisler = siparisler;
    }

    // POST /api/siparisler -> 201 + Location: /api/siparisler/{id}
    [HttpPost]
    [ProducesResponseType<SiparisDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Olustur(SiparisOlusturIstegi istek, CancellationToken ct)
    {
        var siparis = await _siparisler.OlusturAsync(istek, ct);
        return CreatedAtAction(nameof(Getir), new { id = siparis.Id }, siparis);
    }

    // GET /api/siparisler?durum=Odendi              -> tümü
    // GET /api/siparisler?sayfa=2&boyut=20         -> yalnızca o sayfa, toplam sayı X-Toplam-Kayit başlığında
    // Gövde iki durumda da dizi: eski istemciler değişmeden çalışır.
    [HttpGet]
    [ProducesResponseType<List<SiparisDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele(
        [FromQuery] SiparisDurumu? durum, [FromQuery] int? sayfa, [FromQuery] int? boyut, CancellationToken ct)
    {
        if (sayfa is null && boyut is null)
            return Ok(await _siparisler.ListeleAsync(durum, ct));

        var sayfaIstegi = new SayfaIstegi(sayfa ?? 1, boyut ?? SayfaIstegi.VarsayilanBoyut);
        var sonuc = await _siparisler.SayfaGetirAsync(durum, sayfaIstegi, ct);
        Response.Headers["X-Toplam-Kayit"] = sonuc.ToplamKayit.ToString();
        return Ok(sonuc.Ogeler);
    }

    // GET /api/siparisler/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType<SiparisDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Getir(Guid id, CancellationToken ct)
    {
        var siparis = await _siparisler.GetirAsync(id, ct);
        return siparis is null ? NotFound() : Ok(siparis);
    }

    // POST /api/siparisler/{id}/ode
    [HttpPost("{id:guid}/ode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Ode(Guid id, CancellationToken ct)
        => await _siparisler.OdeAsync(id, ct) ? NoContent() : NotFound();

    // POST /api/siparisler/{id}/iptal
    [HttpPost("{id:guid}/iptal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> IptalEt(Guid id, CancellationToken ct)
        => await _siparisler.IptalEtAsync(id, ct) ? NoContent() : NotFound();

    // DELETE /api/siparisler/{id} : yalnızca yönetici (kural SiparisService'te)
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Sil(Guid id, CancellationToken ct)
        => await _siparisler.SilAsync(id, ct) ? NoContent() : NotFound();
}
