using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SiparisLab.Domain.Ortak;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Tests.Ortak;

// "Şu an giriş yapmış kişi"yi taklit eder: gerçek AktifKullanici'ye sahte bir HttpContext verir.
internal static class SahteKullanici
{
    public const string MusteriId = "musteri-1";
    public const string BaskaMusteriId = "musteri-2";
    public const string AdminId = "admin-1";

    public static AktifKullanici Musteri(string id = MusteriId, string adSoyad = "Ali Veli")
        => Olustur(id, adSoyad, Roller.Musteri);

    public static AktifKullanici Admin() => Olustur(AdminId, "Yönetici", Roller.Admin);

    public static AktifKullanici GirisYapmamis()
        => new(new HttpContextAccessor { HttpContext = new DefaultHttpContext() });

    private static AktifKullanici Olustur(string id, string adSoyad, string rol)
    {
        var kimlik = new ClaimsIdentity(
            [new(ClaimTypes.NameIdentifier, id), new(KimlikClaimTurleri.AdSoyad, adSoyad), new(ClaimTypes.Role, rol)],
            "test");
        return new(new HttpContextAccessor { HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(kimlik) } });
    }
}
