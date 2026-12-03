using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

public class SohbetIstegi
{
    [Required]
    [StringLength(500)]
    public string Mesaj { get; set; } = "";
}
