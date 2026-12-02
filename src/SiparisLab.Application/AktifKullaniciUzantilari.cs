// src/SiparisLab.Application/AktifKullaniciUzantilari.cs
using SiparisLab.Domain;

namespace SiparisLab.Application;

// Sahiplik kuralı tek yerde: görme, ödeme ve iptal servisleri aynı soruyu sorar.
internal static class AktifKullaniciUzantilari
{
    public static bool SiparisiYonetebilir(this IAktifKullanici kullanici, Siparis siparis)
        => kullanici.AdminMi || siparis.SahibiMi(kullanici.Id);

    public static string GirisYapmisId(this IAktifKullanici kullanici)
        => kullanici.Id ?? throw new YetkiHatasi("Bu işlem için giriş yapmalısın.");
}
