// tests/SiparisLab.Tests/SahteKullanici.cs
using Moq;
using SiparisLab.Application;

namespace SiparisLab.Tests;

// Servis testlerinde "şu an giriş yapmış kişi"yi taklit eder.
// Gerçekte IAktifKullanici'yi HttpContext'teki cookie ya da JWT doldurur; testte Moq ile veriyoruz.
internal static class SahteKullanici
{
    public const string MusteriId = "musteri-1";
    public const string BaskaMusteriId = "musteri-2";
    public const string AdminId = "admin-1";

    public static IAktifKullanici Musteri(string id = MusteriId, string adSoyad = "Ali Veli")
        => Olustur(id, adSoyad, adminMi: false);

    public static IAktifKullanici Admin()
        => Olustur(AdminId, "Yönetici", adminMi: true);

    public static IAktifKullanici GirisYapmamis()
        => Olustur(null, null, adminMi: false);

    private static IAktifKullanici Olustur(string? id, string? adSoyad, bool adminMi)
    {
        var kullanici = new Mock<IAktifKullanici>();
        kullanici.Setup(k => k.Id).Returns(id);
        kullanici.Setup(k => k.AdSoyad).Returns(adSoyad);
        kullanici.Setup(k => k.AdminMi).Returns(adminMi);
        return kullanici.Object;
    }
}
