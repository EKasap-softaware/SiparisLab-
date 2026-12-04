using System.Text.Json;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Infrastructure.Veritabani;

// Gönderilmeyi bekleyen mesaj. Siparişle aynı SaveChanges'te yazılır (ya ikisi ya hiçbiri).
public class OutboxMesaji
{
    public Guid Id { get; set; }
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GonderilmeTarihi { get; set; }
    public int DenemeSayisi { get; set; }
    public string? SonHata { get; set; }

    public static OutboxMesaji Olustur(SiparisOlusturuldu olay) => new()
    {
        Id = Guid.NewGuid(),
        Icerik = JsonSerializer.Serialize(olay),
        OlusturmaTarihi = DateTime.UtcNow
    };
}
