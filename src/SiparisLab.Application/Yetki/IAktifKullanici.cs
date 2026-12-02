namespace SiparisLab.Application.Yetki;

// "Şu an isteği yapan kim?" Application bunun cookie'den mi JWT'den mi geldiğini bilmez;
// Infrastructure'daki HttpAktifKullanici HttpContext'ten okur, testte Moq ile verilir.
public interface IAktifKullanici
{
    string? Id { get; }        // giriş yapılmamışsa null
    string? AdSoyad { get; }
    bool AdminMi { get; }
}
