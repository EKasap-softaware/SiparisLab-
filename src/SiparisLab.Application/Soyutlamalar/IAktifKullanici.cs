using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Soyutlamalar;

// "Şu an isteği yapan kim, neye izni var?"
public interface IAktifKullanici
{
    string? Id { get; }
    string? AdSoyad { get; }
    bool AdminMi { get; }
    string GirisYapmisId();
    bool Yonetebilir(Siparis siparis);
}
