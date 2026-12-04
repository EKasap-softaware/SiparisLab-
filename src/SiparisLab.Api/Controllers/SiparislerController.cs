using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Siparisler.Komutlar.SiparisIptalEt;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOde;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;
using SiparisLab.Application.Siparisler.Komutlar.SiparisSil;
using SiparisLab.Application.Siparisler.Sorgular.SiparisGetir;
using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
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
    private readonly SiparisOlusturHandler _olustur;
    private readonly SiparisGetirHandler _getir;
    private readonly SiparisleriListeleHandler _listele;
    private readonly SiparisSayfasiGetirHandler _sayfaGetir;
    private readonly SiparisOdeHandler _ode;
    private readonly SiparisIptalEtHandler _iptalEt;
    private readonly SiparisSilHandler _sil;

    public SiparislerController(
        SiparisOlusturHandler olustur, SiparisGetirHandler getir, SiparisleriListeleHandler listele,
        SiparisSayfasiGetirHandler sayfaGetir, SiparisOdeHandler ode, SiparisIptalEtHandler iptalEt, SiparisSilHandler sil)
    {
        _olustur = olustur;
        _getir = getir;
        _listele = listele;
        _sayfaGetir = sayfaGetir;
        _ode = ode;
        _iptalEt = iptalEt;
        _sil = sil;
    }

    // POST /api/siparisler -> 201 + Location: /api/siparisler/{id}
    [HttpPost]
    [ProducesResponseType<SiparisDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Olustur(SiparisOlusturKomutu komut, CancellationToken ct)
    {
        var siparis = await _olustur.IsleAsync(komut, ct);
        return CreatedAtAction(nameof(Getir), new { id = siparis.Id }, siparis);
    }

    // GET /api/siparisler?durum=Odendi              -> tümü
    // GET /api/siparisler?sayfa=2&boyut=20         -> yalnızca o sayfa, toplam sayı X-Toplam-Kayit başlığında
    // Gövde iki durumda da dizi: eski istemciler (MCP sunucusu dahil) değişmeden çalışır.
    [HttpGet]
    [ProducesResponseType<List<SiparisDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listele(
        [FromQuery] SiparisDurumu? durum, [FromQuery] int? sayfa, [FromQuery] int? boyut, CancellationToken ct)
    {
        if (sayfa is null && boyut is null)
            return Ok(await _listele.IsleAsync(new SiparisleriListeleSorgusu(durum), ct));

        var istek = new SayfaIstegi(sayfa ?? 1, boyut ?? SayfaIstegi.VarsayilanBoyut);
        var sonuc = await _sayfaGetir.IsleAsync(new SiparisSayfasiGetirSorgusu(durum, istek), ct);
        Response.Headers["X-Toplam-Kayit"] = sonuc.ToplamKayit.ToString();
        return Ok(sonuc.Ogeler);
    }

    // GET /api/siparisler/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType<SiparisDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Getir(Guid id, CancellationToken ct)
    {
        var siparis = await _getir.IsleAsync(new SiparisGetirSorgusu(id), ct);
        return siparis is null ? NotFound() : Ok(siparis);
    }

    // POST /api/siparisler/{id}/ode
    [HttpPost("{id:guid}/ode")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Ode(Guid id, CancellationToken ct)
        => await _ode.IsleAsync(new SiparisOdeKomutu(id), ct) ? NoContent() : NotFound();

    // POST /api/siparisler/{id}/iptal
    [HttpPost("{id:guid}/iptal")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> IptalEt(Guid id, CancellationToken ct)
        => await _iptalEt.IsleAsync(new SiparisIptalEtKomutu(id), ct) ? NoContent() : NotFound();

    // DELETE /api/siparisler/{id} : yalnızca yönetici (kural SiparisSilHandler'da)
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Sil(Guid id, CancellationToken ct)
        => await _sil.IsleAsync(new SiparisSilKomutu(id), ct) ? NoContent() : NotFound();
}
