using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Api.Sozlesmeler;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Application.Servisler;
using SiparisLab.Domain;

namespace SiparisLab.Api.Controllers;

// [Authorize]: geçerli JWT olmadan gelen istek buraya hiç girmez, 401 döner.
[Authorize]
[ApiController]
[Route("api/siparisler")]
[Produces("application/json")]
public class SiparislerController : ControllerBase
{
    private readonly SiparisServisi _servis;
    private readonly SiparisSorguServisi _sorgu;

    public SiparislerController(SiparisServisi servis, SiparisSorguServisi sorgu)
    {
        _servis = servis;
        _sorgu = sorgu;
    }

    // POST /api/siparisler -> 201 + Location: /api/siparisler/{id}
    [HttpPost]
    [ProducesResponseType<SiparisYaniti>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Olustur(SiparisOlusturIstegi istek, CancellationToken ct)
    {
        var siparis = await _servis.SiparisOlusturAsync(istek.Tutar, ct);
        return CreatedAtAction(nameof(Getir), new { id = siparis.Id }, SiparisYaniti.Siparisten(siparis));
    }

    // GET /api/siparisler?durum=Odendi              -> tümü
    // GET /api/siparisler?sayfa=2&boyut=20         -> yalnızca o sayfa, toplam sayı X-Toplam-Kayit başlığında
    // Gövde iki durumda da dizi: eski istemciler (MCP sunucusu dahil) değişmeden çalışır.
    [HttpGet]
    [ProducesResponseType<List<SiparisYaniti>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Listele(
        [FromQuery] SiparisDurumu? durum, [FromQuery] int? sayfa, [FromQuery] int? boyut, CancellationToken ct)
    {
        if (sayfa is null && boyut is null)
            return Ok((await _sorgu.ListeleAsync(durum, ct)).Select(SiparisYaniti.Siparisten).ToList());

        var istek = new SayfaIstegi(sayfa ?? 1, boyut ?? SayfaIstegi.VarsayilanBoyut);
        var sonuc = await _sorgu.SayfaGetirAsync(durum, istek, ct);
        Response.Headers["X-Toplam-Kayit"] = sonuc.ToplamKayit.ToString();
        return Ok(sonuc.Ogeler.Select(SiparisYaniti.Siparisten).ToList());
    }

    // GET /api/siparisler/{id}
    [HttpGet("{id:guid}")]
    [ProducesResponseType<SiparisYaniti>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Getir(Guid id, CancellationToken ct)
    {
        var siparis = await _sorgu.GetirAsync(id, ct);
        return siparis is null ? NotFound() : Ok(SiparisYaniti.Siparisten(siparis));
    }
}
