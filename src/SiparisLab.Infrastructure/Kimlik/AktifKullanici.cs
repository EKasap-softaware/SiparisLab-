using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Infrastructure;

// "Şu an isteği yapan kim, neye izni var?" İsteğin HttpContext.User'ından okur.
// Web'de User'ı cookie, Api'de JWT doldurur; claim adları farklı olabildiği için ikisine de bakar.
public class AktifKullanici : IAktifKullanici
{
    private readonly IHttpContextAccessor _erisim;

    public AktifKullanici(IHttpContextAccessor erisim)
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

    public string GirisYapmisId() => Id ?? throw new YetkiHatasi("Bu işlem için giriş yapmalısın.");

    // Sahiplik kuralı: yönetici her siparişi, müşteri yalnızca kendininkini yönetir.
    public bool Yonetebilir(Siparis siparis) => AdminMi || siparis.SahibiMi(Id);
}
