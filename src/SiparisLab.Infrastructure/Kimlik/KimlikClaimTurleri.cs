// src/SiparisLab.Infrastructure/Kimlik/KimlikClaimTurleri.cs
namespace SiparisLab.Infrastructure;

// Claim: oturumdaki kullanıcıya iliştirilmiş "kimlik bilgisi" (ad, rol, id...).
// Cookie ve JWT aynı adları kullanır ki HttpAktifKullanici ikisini de aynı şekilde okusun.
public static class KimlikClaimTurleri
{
    public const string AdSoyad = "ad_soyad";
}
