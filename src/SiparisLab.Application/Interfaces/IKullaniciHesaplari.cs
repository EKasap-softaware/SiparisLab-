namespace SiparisLab.Application.Interfaces;

// Giriş hesabı işleri. Application, ASP.NET Identity'yi bilmez.
public interface IKullaniciHesaplari
{
    // Personel rolünde hesap açar, kullanıcı kimliğini döner. Şifre kurala uymazsa ya da e-posta kayıtlıysa DomainHatasi.
    Task<string> PersonelHesabiAcAsync(string adSoyad, string eposta, string sifre, CancellationToken ct = default);

    // Hesap açıldı ama personel kaydı yazılamadıysa geri almak için.
    Task SilAsync(string kullaniciId);
}
