using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Web.Models;

// Enum adları kodda Türkçe karakter içermiyor (Odendi, Iptal). Ekranda düzgün görünmeleri için çeviri burada.
// Bu bir ekran işi olduğu için Domain'de değil, Web'de duruyor.
public static class SiparisDurumuGosterim
{
    public static string Gorunen(this SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Yeni => "Yeni",
        SiparisDurumu.Odendi => "Ödendi",
        SiparisDurumu.Iptal => "İptal",
        _ => durum.ToString()
    };

    // Bootstrap rozet rengi
    public static string RozetSinifi(this SiparisDurumu durum) => durum switch
    {
        SiparisDurumu.Yeni => "bg-primary",
        SiparisDurumu.Odendi => "bg-success",
        SiparisDurumu.Iptal => "bg-secondary",
        _ => "bg-light text-dark"
    };
}
