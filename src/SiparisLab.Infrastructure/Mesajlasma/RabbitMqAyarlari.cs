namespace SiparisLab.Infrastructure;

// RabbitMQ'ya nasıl bağlanılacağını tutan ayarlar. appsettings.json'daki "RabbitMq" bölümünden okunur.
// Şifre dosyaya değil, user-secrets ya da ortam değişkenine (RabbitMq__Sifre) yazılır.
public class RabbitMqAyarlari
{
    // RabbitMQ sunucusunun adresi. Docker compose içinde servis adı ("rabbitmq"), bilgisayarda "localhost".
    public string Host { get; set; } = "localhost";

    // AMQP portu (programların bağlandığı port). 15672 yönetim sayfasıdır, buraya yazılmaz.
    public int Port { get; set; } = 5672;

    public string KullaniciAdi { get; set; } = "guest";

    public string Sifre { get; set; } = "";

    // Olayların gönderildiği ana kuyruk. Yayıncı buraya yazar, BildirimWorker buradan okar.
    public string Kuyruk { get; set; } = "siparis-olaylari";

    // İşlenemeyen mesajların düştüğü "ölü mektup" (dead-letter) kuyruğu. Elle incelenir.
    public string HataKuyrugu { get; set; } = "siparis-olaylari.hata";
}
