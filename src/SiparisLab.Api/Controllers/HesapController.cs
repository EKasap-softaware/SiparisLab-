// src/SiparisLab.Api/Controllers/HesapController.cs
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Application;
using SiparisLab.Infrastructure;

namespace SiparisLab.Api.Controllers;

public record GirisIstegi(
    [Required(ErrorMessage = "E-posta zorunlu.")] string Eposta,
    [Required(ErrorMessage = "Şifre zorunlu.")] string Sifre);

public record GirisYaniti(string Token, DateTime GecerlilikSonu);

public record HesapYaniti(string Id, string AdSoyad, string? Eposta, IList<string> Roller);

[ApiController]
[Route("api/hesap")]
[Produces("application/json")]
public class HesapController : ControllerBase
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SignInManager<Kullanici> _giris;
    private readonly TokenUretici _tokenUretici;
    private readonly IAktifKullanici _aktif;

    public HesapController(UserManager<Kullanici> kullanicilar, SignInManager<Kullanici> giris, TokenUretici tokenUretici, IAktifKullanici aktif)
    {
        _kullanicilar = kullanicilar;
        _giris = giris;
        _tokenUretici = tokenUretici;
        _aktif = aktif;
    }

    // POST /api/hesap/giris -> 200 { token, gecerlilikSonu } ya da 401
    [HttpPost("giris")]
    [AllowAnonymous]
    [ProducesResponseType<GirisYaniti>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Giris(GirisIstegi istek)
    {
        var kullanici = await _kullanicilar.FindByEmailAsync(istek.Eposta);

        // lockoutOnFailure: art arda hatalı denemede hesap geçici kilitlenir (kaba kuvvet saldırısına karşı).
        var sonuc = kullanici is null
            ? Microsoft.AspNetCore.Identity.SignInResult.Failed
            : await _giris.CheckPasswordSignInAsync(kullanici, istek.Sifre, lockoutOnFailure: true);

        if (sonuc.IsLockedOut)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Hesap kilitli",
                detail: "Çok fazla hatalı deneme yapıldı. Birkaç dakika sonra tekrar dene.");

        // "E-posta yok" ile "şifre yanlış" aynı mesajı verir: hangi e-postanın kayıtlı olduğu sızmasın.
        if (!sonuc.Succeeded)
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Giriş başarısız",
                detail: "E-posta ya da şifre hatalı.");

        var roller = await _kullanicilar.GetRolesAsync(kullanici!);
        var (token, gecerlilikSonu) = _tokenUretici.Uret(kullanici!, roller);
        return Ok(new GirisYaniti(token, gecerlilikSonu));
    }

    // GET /api/hesap/ben -> token'ın sahibi kim (chatbot ve test için kullanışlı)
    [HttpGet("ben")]
    [Authorize]
    [ProducesResponseType<HesapYaniti>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Ben()
    {
        var kullanici = await _kullanicilar.FindByIdAsync(_aktif.Id!);
        if (kullanici is null)
            return Unauthorized();

        var roller = await _kullanicilar.GetRolesAsync(kullanici);
        return Ok(new HesapYaniti(kullanici.Id, kullanici.AdSoyad, kullanici.Email, roller));
    }
}
