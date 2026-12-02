// src/SiparisLab.Api/Kimlik/TokenUretici.cs
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SiparisLab.Infrastructure;

namespace SiparisLab.Api;

// JWT (JSON Web Token): "bu kişi şu kullanıcıdır, şu rollere sahiptir, şu saate kadar geçerli" bilgisinin
// gizli anahtarla imzalanmış hali. Sunucu oturum tutmaz; her istekte imzayı doğrular (stateless).
public class TokenUretici
{
    private readonly JwtAyarlari _ayarlar;

    public TokenUretici(JwtAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
    }

    public (string Token, DateTime GecerlilikSonu) Uret(Kullanici kullanici, IEnumerable<string> roller)
    {
        var gecerlilikSonu = DateTime.UtcNow.AddMinutes(_ayarlar.GecerlilikDakika);

        // Kısa, standart claim adları (sub, email, role). Program.cs'te MapInboundClaims=false ile aynen okunur.
        var claimler = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, kullanici.Id),
            new(JwtRegisteredClaimNames.Email, kullanici.Email ?? ""),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),   // token'ın kendi kimliği
            new(KimlikClaimTurleri.AdSoyad, kullanici.AdSoyad),
        };
        claimler.AddRange(roller.Select(r => new Claim("role", r)));

        var anahtar = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_ayarlar.Anahtar));
        var tarif = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claimler),
            Issuer = _ayarlar.Yayinci,
            Audience = _ayarlar.Hedef,
            Expires = gecerlilikSonu,
            SigningCredentials = new SigningCredentials(anahtar, SecurityAlgorithms.HmacSha256)
        };

        return (new JsonWebTokenHandler().CreateToken(tarif), gecerlilikSonu);
    }
}
