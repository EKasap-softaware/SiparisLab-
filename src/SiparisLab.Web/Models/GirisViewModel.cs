using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

public class GirisViewModel
{
    [Display(Name = "E-posta")]
    [Required(ErrorMessage = "E-posta zorunlu.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi yaz.")]
    public string Eposta { get; set; } = "";

    [Display(Name = "Şifre")]
    [Required(ErrorMessage = "Şifre zorunlu.")]
    [DataType(DataType.Password)]   // input type="password" olarak çizilir
    public string Sifre { get; set; } = "";

    // İşaretlenirse cookie kalıcı olur: tarayıcı kapanıp açılınca da oturum sürer.
    [Display(Name = "Beni hatırla")]
    public bool BeniHatirla { get; set; }
}
