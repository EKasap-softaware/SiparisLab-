using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Infrastructure
{
    public static class RabbitMqKurulum
    {
        public static ConnectionFactory FabrikaOlustur(RabbitMqAyarlari ayarlar) => new()

        {
            HostName = ayarlar.Host,
            Port = ayarlar.Port,
            UserName = ayarlar.KullaniciAdi,
            Password = ayarlar.Sifre
        };
        public static async Task KuyruklariKurAsync(IChannel kanal, RabbitMqAyarlari ayarlar, CancellationToken ct = default)
        {
            await kanal.QueueDeclareAsync(ayarlar.HataKuyrugu, durable: true, exclusive: false, autoDelete: false, arguments: null, cancellationToken: ct);
            var argumanlar=new Dictionary<string, object?>
            {
                { "x-dead-letter-exchange", "" },
                { "x-dead-letter-routing-key", ayarlar.HataKuyrugu }
            };
            await kanal.QueueDeclareAsync(ayarlar.Kuyruk, durable: true, exclusive: false, autoDelete: false, arguments: argumanlar, cancellationToken: ct);
        }
    }
}
