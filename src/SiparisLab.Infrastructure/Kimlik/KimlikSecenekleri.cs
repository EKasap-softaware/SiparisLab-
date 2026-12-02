// src/SiparisLab.Infrastructure/Kimlik/KimlikSecenekleri.cs
using Microsoft.AspNetCore.Identity;

namespace SiparisLab.Infrastructure;

// Şifre, kilitlenme ve kullanıcı kuralları tek yerde. Web (cookie) ve Api (JWT) ikisi de bunu kullanır;
// ayrı ayrı yazılsaydı bir uygulamada geçen şifre diğerinde reddedilebilirdi.
public static class KimlikSecenekleri
{
    public static void Uygula(IdentityOptions o)
    {
        o.User.RequireUniqueEmail = true;

        o.Password.RequiredLength = 8;
        o.Password.RequireDigit = true;
        o.Password.RequireLowercase = true;
        o.Password.RequireUppercase = true;
        o.Password.RequireNonAlphanumeric = false;   // özel karakter zorunlu değil; uzunluk daha etkili

        // Kaba kuvvet (brute force) koruması: 5 hatalı denemede hesap 5 dakika kilitlenir.
        o.Lockout.MaxFailedAccessAttempts = 5;
        o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    }
}
