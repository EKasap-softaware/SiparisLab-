using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

// Şifrenin "en az 8 karakter, rakam, büyük/küçük harf" kuralları burada değil Identity ayarlarında (Program.cs):
// tek yerde dursun, Api'den kayıt eklenirse de aynı kural geçerli olsun.
public class KayitViewModel
{
    [Display(Name = "Ad soyad")]
    [Required(ErrorMessage = "Ad soyad zorunlu.")]
    [StringLength(200, ErrorMessage = "Ad soyad en fazla 200 karakter olabilir.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunlu.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yaz.")]
    public string Eposta { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunlu.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Şifre (tekrar)")]
    [Required(ErrorMessage = "Şifreyi tekrar yaz.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Sifre), ErrorMessage = "Şifreler aynı değil.")]
    public string SifreTekrar { get; set; } = "";
}
