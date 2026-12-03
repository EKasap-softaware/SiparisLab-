using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Web.Models;

// Sipariş oluşturma formunun verisi. Formdaki input'lar isimlerine göre bu özelliklere dolar (model binding).
// Müşteri adı formda yok: sipariş giriş yapan kişi adına açılır (ad hesaptan gelir).
public class SiparisOlusturViewModel
{
    // decimal? : kutu boş bırakılırsa null olur, böylece [Required] "girilmedi" durumunu yakalayabilir.
    // "Tutar sıfırdan büyük olmalı" kuralı burada değil, Domain'de (Siparis yapıcısı) duruyor.
    [Display(Name = "Tutar (₺)")]
    [Required(ErrorMessage = "Tutar zorunlu.")]
    public decimal? Tutar { get; set; }
}
