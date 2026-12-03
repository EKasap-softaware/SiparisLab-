namespace SiparisLab.Infrastructure.Sohbet;

public class MongoAyarlari
{
    public string Host { get; set; } = "localhost";
    public int Port { get; set; } = 27017;
    public string KullaniciAdi { get; set; } = "siparislab";
    public string Sifre { get; set; } = "";

    // Langflow'daki hafıza bileşenleri de bu veritabanını kullanır.
    public string Veritabani { get; set; } = "siparislab_chat";
}
