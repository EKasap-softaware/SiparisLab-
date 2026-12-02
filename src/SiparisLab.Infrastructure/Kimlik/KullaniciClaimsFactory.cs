// src/SiparisLab.Infrastructure/Kimlik/KullaniciClaimsFactory.cs
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace SiparisLab.Infrastructure;

// Web'de giriş yapılınca Identity cookie'ye id, e-posta ve rolleri yazar.
// Biz "ad_soyad"ı da ekliyoruz: sipariş açarken müşteri adı her istekte veritabanına gitmeden buradan okunur.
public class KullaniciClaimsFactory : UserClaimsPrincipalFactory<Kullanici, IdentityRole>
{
    public KullaniciClaimsFactory(
        UserManager<Kullanici> userManager,
        RoleManager<IdentityRole> roleManager,
        IOptions<IdentityOptions> options)
        : base(userManager, roleManager, options)
    {
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(Kullanici kullanici)
    {
        var kimlik = await base.GenerateClaimsAsync(kullanici);
        kimlik.AddClaim(new Claim(KimlikClaimTurleri.AdSoyad, kullanici.AdSoyad));
        return kimlik;
    }
}
