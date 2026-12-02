// src/SiparisLab.Api/SiparisOlusturIstegi.cs
using System.ComponentModel.DataAnnotations;

namespace SiparisLab.Api;

// Biçim kontrolü burada: [ApiController] bu kurallar bozulursa controller'a hiç girmeden
// 400 + ValidationProblemDetails döner. Sınırlar Web formuyla (SiparisOlusturViewModel) aynı.
// "Tutar sıfırdan büyük olmalı" bir iş kuralı; o Domain'de (Siparis yapıcısı) kalır.
public record SiparisOlusturIstegi(
    [Required(ErrorMessage = "Müşteri adı zorunlu.")]
    [StringLength(200, ErrorMessage = "Müşteri adı en fazla 200 karakter olabilir.")]
    string MusteriAdi,
    decimal Tutar);
