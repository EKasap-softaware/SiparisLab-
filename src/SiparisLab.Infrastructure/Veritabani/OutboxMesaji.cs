namespace SiparisLab.Infrastructure.Veritabani;

// Gönderilmeyi bekleyen olay. Domain'e ait değil: mesajlaşmanın altyapı ayrıntısı.
public class OutboxMesaji
{
    public Guid Id { get; set; }
    public string Icerik { get; set; } = "";
    public DateTime OlusturmaTarihi { get; set; }
    public DateTime? GonderilmeTarihi { get; set; }
    public int DenemeSayisi { get; set; }
    public string? SonHata { get; set; }
}
