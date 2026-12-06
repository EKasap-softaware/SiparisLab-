using System.Text.Json;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Infrastructure.Veritabani;

// Gönderilmeyi bekleyen mesaj. Olayı üreten veriyle aynı SaveChanges'te yazılır (ya ikisi ya hiçbiri).
public class OutboxMesaji
{
    public Guid Id { get; set; }
    public string? Tur { get; set; }          // olayın sınıf adı; eski kayıtlarda boş (= SiparisOlusturuldu)
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GonderilmeTarihi { get; set; }
    public int DenemeSayisi { get; set; }
    public string? SonHata { get; set; }

    // Bir domain olayından outbox satırı üretir. olay: sipariş oluşturuldu, izin sonuçlandı gibi olay nesnesi.
    // Tur olayın sınıf adı, Icerik olayın JSON hâli olur; gönderim zamanı alanları sonra doldurulur.
    public static OutboxMesaji Olustur(IDomainOlayi olay) => new()
    {
        Id = Guid.NewGuid(),
        Tur = olay.GetType().Name,
        Icerik = JsonSerializer.Serialize(olay, olay.GetType()),
        OlusturmaTarihi = DateTime.UtcNow
    };
}
