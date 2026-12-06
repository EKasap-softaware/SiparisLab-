namespace SiparisLab.Infrastructure.Kimlik;

// Claim: oturumdaki kullanıcıya iliştirilmiş "kimlik bilgisi" (ad, rol, id...).
// Cookie ve JWT aynı adları kullanır ki AktifKullanici ikisini de aynı şekilde okusun.
public static class KimlikClaimTurleri
{
    public const string AdSoyad = "ad_soyad";
}
