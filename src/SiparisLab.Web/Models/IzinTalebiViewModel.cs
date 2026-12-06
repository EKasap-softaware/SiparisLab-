using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

public class IzinTalebiViewModel
{
    [Display(Name = "Başlangıç")]
    [Required(ErrorMessage = "Başlangıç tarihi zorunlu.")]
    public DateOnly? Baslangic { get; set; }

    [Display(Name = "Bitiş (bu gün dahil)")]
    [Required(ErrorMessage = "Bitiş tarihi zorunlu.")]
    public DateOnly? Bitis { get; set; }

    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }
}
