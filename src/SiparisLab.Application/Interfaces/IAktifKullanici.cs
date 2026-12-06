namespace SiparisLab.Application.Interfaces;

// "Şu an isteği yapan kim?" Neye izni olduğuna servisler karar verir.
public interface IAktifKullanici
{
    string? Id { get; }
    string? AdSoyad { get; }
    bool AdminMi { get; }
    string GirisYapmisId();
}
