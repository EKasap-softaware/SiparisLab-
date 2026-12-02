using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

// Sipariş oluşturma formunun verisi. Formdaki input'lar isimlerine göre bu özelliklere dolar (model binding).
public class SiparisOlusturViewModel
{
    [Display(Name = "Müşteri adı")]
    [Required(ErrorMessage = "Müşteri adı zorunlu.")]
    [StringLength(200, ErrorMessage = "Müşteri adı en fazla 200 karakter olabilir.")]
    public string MusteriAdi { get; set; } = "";

    // decimal? : kutu boş bırakılırsa null olur, böylece [Required] "girilmedi" durumunu yakalayabilir.
    // "Tutar sıfırdan büyük olmalı" kuralı burada değil, Domain'de (Siparis yapıcısı) duruyor.
    [Display(Name = "Tutar (₺)")]
    [Required(ErrorMessage = "Tutar zorunlu.")]
    public decimal? Tutar { get; set; }
}
