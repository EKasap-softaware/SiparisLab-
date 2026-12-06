using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

public class PersonelOlusturViewModel
{
    [Display(Name = "Ad soyad")]
    [Required(ErrorMessage = "Ad soyad zorunlu.")]
    public string AdSoyad { get; set; } = "";

    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunlu.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yaz.")]
    public string Eposta { get; set; } = "";

    [Display(Name = "İlk şifre")]
    [Required(ErrorMessage = "Şifre zorunlu.")]
    [DataType(DataType.Password)]
    public string Sifre { get; set; } = "";

    [Display(Name = "Departman")]
    [Required(ErrorMessage = "Departman seç.")]
    public Guid? DepartmanId { get; set; }

    [Display(Name = "Unvan")]
    [Required(ErrorMessage = "Unvan zorunlu.")]
    public string Unvan { get; set; } = "";

    [Display(Name = "İşe giriş tarihi")]
    [Required(ErrorMessage = "İşe giriş tarihi zorunlu.")]
    public DateOnly? IseGirisTarihi { get; set; }
}
