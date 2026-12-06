using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Siparisler.Olaylar;

// "Sipariş oluştu" mesajı: Web/Api yazar, RabbitMQ taşır, Worker okur.
// MusteriId sonradan eklendi; bekleyen eski mesajlarda boş (null) gelir. 
public record SiparisOlusturuldu(
    Guid SiparisId, string MusteriAdi, decimal Tutar, DateTime OlusturmaTarihi, string? MusteriId = null) : IDomainOlayi;
