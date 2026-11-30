namespace SiparisLab.Infrastructure;

public class RabbitMqAyarlari
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string KullaniciAdi { get; set; } = "guest";
    public string Sifre { get; set; } = "<SILINDI>";
    public string Kuyruk { get; set; } = "siparis-olaylari";
    public string HataKuyrugu { get; set; } = "siparis-olaylari.hata";
}