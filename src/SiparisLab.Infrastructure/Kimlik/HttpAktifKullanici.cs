// src/SiparisLab.Infrastructure/Kimlik/HttpAktifKullanici.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SiparisLab.Application;

namespace SiparisLab.Infrastructure;

// IAktifKullanici'nin gerçek hali: isteğin HttpContext.User'ından okur.
// Web'de User'ı cookie, Api'de JWT doldurur; claim adları farklı olabildiği için ikisine de bakar.
public class HttpAktifKullanici : IAktifKullanici
{
    private readonly IHttpContextAccessor _erisim;

    public HttpAktifKullanici(IHttpContextAccessor erisim)
    {
        _erisim = erisim;
    }

    // Giriş yapılmamışsa null: aşağıdaki özellikler bu yüzden tek bir kontrol yapar.
    private ClaimsPrincipal? GirisYapmisKullanici
        => _erisim.HttpContext?.User is { Identity.IsAuthenticated: true } kullanici ? kullanici : null;

    public string? Id => GirisYapmisKullanici is { } k
        ? k.FindFirstValue(ClaimTypes.NameIdentifier) ?? k.FindFirstValue("sub")   // cookie ?? JWT
        : null;

    public string? AdSoyad => GirisYapmisKullanici?.FindFirstValue(KimlikClaimTurleri.AdSoyad);

    public bool AdminMi => GirisYapmisKullanici?.IsInRole(Roller.Admin) == true;
}
