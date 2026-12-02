// src/SiparisLab.Application/YetkiHatasi.cs
namespace SiparisLab.Application;

// Kullanıcı kim olduğu belli ama bu işi yapmaya yetkisi yok (ör. müşteri silmeye çalışıyor).
// DomainHatasi'ndan ayrı: o "iş kuralı bozuldu" (400), bu "yetkin yok" (403).
public class YetkiHatasi : Exception
{
    public YetkiHatasi(string mesaj) : base(mesaj)
    {
    }
}
