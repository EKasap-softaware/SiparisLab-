using SiparisLab.Application.Siparisler;

namespace SiparisLab.Application.Ozet;

// Ana sayfadaki kartlar ve grafik. Personel/departman sayıları yalnızca yöneticiye dolar (başkasında null).
public record OzetDto(
    int ToplamSiparis,
    int YeniSiparis,
    int OdenenSiparis,
    int IptalSiparis,
    decimal Ciro,
    int BekleyenIzin,
    int? PersonelSayisi,
    int? DepartmanSayisi,
    List<AylikCiro> SonAylar,
    List<SiparisDto> SonSiparisler);

// Ay başına ödenmiş siparişlerin toplamı (grafik için).
public record AylikCiro(string Ay, decimal Tutar);
