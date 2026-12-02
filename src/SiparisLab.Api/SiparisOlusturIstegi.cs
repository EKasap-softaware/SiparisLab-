// src/SiparisLab.Api/SiparisOlusturIstegi.cs
namespace SiparisLab.Api;

// Müşteri adı artık istekte yok: sipariş token'daki kullanıcı adına açılır, kimse başkası adına sipariş açamaz.
// "Tutar sıfırdan büyük olmalı" bir iş kuralı; o Domain'de (Siparis yapıcısı) kalır.
public record SiparisOlusturIstegi(decimal Tutar);
