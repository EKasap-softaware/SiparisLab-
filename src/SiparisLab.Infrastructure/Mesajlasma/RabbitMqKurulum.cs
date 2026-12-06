using RabbitMQ.Client;

namespace SiparisLab.Infrastructure.Mesajlasma;

// Hem yayıncının hem de tüketicinin (Worker) ortak kullandığı bağlantı ve kuyruk kurulumu.
// İkisi de aynı kuyruğu aynı ayarlarla tanımlar; RabbitMQ farklı ayarla tanımlanmış kuyruğu reddeder.
public static class RabbitMqKurulum
{
    // Bağlantı üreten "fabrika" nesnesini hazırlar. Henüz bağlanmaz; bağlanmak için CreateConnectionAsync çağrılır.
    // ayarlar: adres, port, kullanıcı adı ve şifre (appsettings'ten gelen RabbitMqAyarlari).
    public static ConnectionFactory FabrikaOlustur(RabbitMqAyarlari ayarlar) => new()
    {
        HostName = ayarlar.Host,
        Port = ayarlar.Port,
        UserName = ayarlar.KullaniciAdi,
        Password = ayarlar.Sifre
    };

    // Ana kuyruğu ve hata kuyruğunu oluşturur. Zaten varsa hiçbir şey yapmaz, bu yüzden her başlangıçta çağrılabilir.
    // kanal: açık RabbitMQ kanalı (bağlantının içindeki iş hattı).
    // ayarlar: kuyrukların adları (Kuyruk ve HataKuyrugu).
    // ct: iptal belirteci; uygulama kapanırken beklemeyi keser.
    public static async Task KuyruklariKurAsync(IChannel kanal, RabbitMqAyarlari ayarlar, CancellationToken ct = default)
    {
        // Önce hata kuyruğu: ana kuyruk ona yönlendireceği için o var olmalı.
        // durable: true      -> RabbitMQ yeniden başlasa da kuyruk silinmez.
        // exclusive: false   -> yalnızca bu bağlantı değil, herkes kullanabilir.
        // autoDelete: false  -> son tüketici ayrılınca kuyruk silinmez.
        await kanal.QueueDeclareAsync(ayarlar.HataKuyrugu, durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: ct);

        // Ana kuyruğa "ölü mektup" kuralı eklenir: tüketici mesajı reddederse (nack, requeue: false)
        // mesaj kaybolmaz, "" (varsayılan exchange) üzerinden HataKuyrugu'na gider.
        var argumanlar = new Dictionary<string, object?>
        {
            { "x-dead-letter-exchange", "" },
            { "x-dead-letter-routing-key", ayarlar.HataKuyrugu }
        };
        await kanal.QueueDeclareAsync(ayarlar.Kuyruk, durable: true, exclusive: false, autoDelete: false, arguments: argumanlar, cancellationToken: ct);
    }
}
