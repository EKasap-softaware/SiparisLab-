// src/SiparisLab.Infrastructure/Kimlik/Kullanici.cs
using Microsoft.AspNetCore.Identity;

namespace SiparisLab.Infrastructure;

// Identity'nin hazır kullanıcısı (IdentityUser: Id, Email, PasswordHash, kilitlenme...) + bizim alanımız.
// Infrastructure'da duruyor: Domain Identity'yi tanımaz, Siparis yalnızca MusteriId (string) tutar.
public class Kullanici : IdentityUser
{
    public string AdSoyad { get; set; } = "";
}
