// src/SiparisLab.Api/Controllers/SiparislerController.cs
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Api.Controllers;

[ApiController]
[Route("api/siparisler")]
public class SiparislerController : ControllerBase
{
    private readonly SiparisServisi _servis;
    private readonly SiparisSorguServisi _sorgu;

    public SiparislerController(SiparisServisi servis, SiparisSorguServisi sorgu)
    {
        _servis = servis;
        _sorgu = sorgu;
    }

    [HttpPost]
    public async Task<IActionResult> Olustur(SiparisOlusturIstegi istek, CancellationToken ct)
    {
        var siparis = await _servis.SiparisOlusturAsync(istek.MusteriAdi, istek.Tutar, ct);
        return CreatedAtAction(nameof(Getir), new { id = siparis.Id }, siparis);
    }
   

    [HttpGet]
    public async Task<IActionResult> Listele([FromQuery] SiparisDurumu? durum, CancellationToken ct)
        => Ok(await _sorgu.ListeleAsync(durum, ct));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Getir(Guid id, CancellationToken ct)
    {
        var siparis = await _sorgu.GetirAsync(id, ct);
        return siparis is null ? NotFound() : Ok(siparis);
    }
}