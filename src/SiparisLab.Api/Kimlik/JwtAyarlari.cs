// src/SiparisLab.Api/Kimlik/JwtAyarlari.cs
namespace SiparisLab.Api;

// appsettings "Jwt" bölümü. Anahtar GİZLİDİR: appsettings.json'da boş, gerçek değer
// git'e girmeyen appsettings.Development.json'da ya da Jwt__Anahtar ortam değişkeninde.
public class JwtAyarlari
{
    public string Anahtar { get; set; } = "";       // HMAC-SHA256 için en az 32 bayt
    public string Yayinci { get; set; } = "SiparisLab";   // iss: token'ı kim üretti
    public string Hedef { get; set; } = "SiparisLab";     // aud: token kimin için
    public int GecerlilikDakika { get; set; } = 60;

    public const int EnKisaAnahtarUzunlugu = 32;
}
