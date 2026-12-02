// tests/SiparisLab.Tests/TokenUreticiTests.cs
using Microsoft.IdentityModel.JsonWebTokens;
using SiparisLab.Api;
using SiparisLab.Infrastructure;

namespace SiparisLab.Tests;

public class TokenUreticiTests
{
    private static readonly JwtAyarlari Ayarlar = new()
    {
        Anahtar = new string('x', 64),   // test anahtarı; gerçek anahtar gizli ayar dosyasında
        Yayinci = "SiparisLab",
        Hedef = "SiparisLab",
        GecerlilikDakika = 60
    };

    [Fact]
    public void Token_kullanici_kimligini_adini_ve_rollerini_tasir()
    {
        var kullanici = new Kullanici { Id = "k-1", Email = "ali@ornek.com", AdSoyad = "Ali Veli" };

        var (token, gecerlilikSonu) = new TokenUretici(Ayarlar).Uret(kullanici, ["Musteri"]);

        var okunan = new JsonWebTokenHandler().ReadJsonWebToken(token);
        Assert.Equal("k-1", okunan.Subject);
        Assert.Equal("Ali Veli", okunan.GetClaim(KimlikClaimTurleri.AdSoyad).Value);
        Assert.Equal("ali@ornek.com", okunan.GetClaim("email").Value);
        Assert.Contains(okunan.Claims, c => c.Type == "role" && c.Value == "Musteri");
        Assert.Equal("SiparisLab", okunan.Issuer);
        Assert.True(gecerlilikSonu > DateTime.UtcNow.AddMinutes(59));
    }
}
