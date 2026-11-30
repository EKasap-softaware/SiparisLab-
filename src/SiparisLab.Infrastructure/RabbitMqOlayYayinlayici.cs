using RabbitMQ.Client;
using SiparisLab.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace SiparisLab.Infrastructure
{
    public  class RabbitMqOlayYayinlayici : ISiparisOlayYayinlayici, IAsyncDisposable 
    {
        private readonly RabbitMqAyarlari _ayarlar;
        private readonly SemaphoreSlim _kilit = new(1, 1);// SemaphoreSlim, aynı anda yalnızca bir iş parçacığının belirli bir kod bloğunu çalıştırmasına izin verir. Bu, çoklu iş parçacıkları arasında kaynaklara erişimi senkronize etmek için kullanılır.Yani kanala 2 tani tgred aynı and akullanamaz.
        private IConnection? _baglanti;
        private IChannel? _kanal;
        public RabbitMqOlayYayinlayici(RabbitMqAyarlari ayarlar )
        {_ayarlar = ayarlar;

        }
        public async Task YayinlaAsync(SiparisOlusturuldu olay , CancellationToken ct = default)
        {
            await _kilit.WaitAsync(ct);//SemaphoreSlim, aynı anda yalnızca bir iş parçacığının belirli bir kod bloğunu çalıştırmasına izin verir. Bu, çoklu iş parçacıkları arasında kaynaklara erişimi senkronize etmek için kullanılır.Yani kanala 2 tane thread aynı anda kullanamaz.
            try
            {
                if(_kanal is not { IsOpen: true })
                {
                    _baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(ct);
                    _kanal = await _baglanti.CreateChannelAsync(cancellationToken: ct); 
                    await RabbitMqKurulum.KuyruklariKurAsync(_kanal, _ayarlar, ct);

                }
                var govde=JsonSerializer.SerializeToUtf8Bytes(olay);//olay nesnesini jsona çevirip byte dizisine dönüştürüyor. RabbitMQ mesajları byte dizisi olarak gönderir.
                var ozellikler=new BasicProperties { Persistent=true , ContentType="application/json"};//mesjaların etiketlerini diske yazar sunucununn çökme ihtimaline karşılık. Persistent = true: mesaj diske yazılır. durable kuyrukla birlikte RabbitMQ yeniden başlasa da kalır.
                await _kanal.BasicPublishAsync(exchange:"",routingKey:_ayarlar.Kuyruk,mandatory:false,basicProperties:ozellikler,body:govde,cancellationToken:ct);//BasicPublishAsync, RabbitMQ'ya mesaj göndermek için kullanılır. exchange: mesajın gönderileceği değişim (exchange) adı. routingKey: mesajın yönlendirileceği kuyruk adı. mandatory: true ise, eğer kuyruk yoksa mesaj geri döner. basicProperties: mesajın özellikleri (örneğin kalıcılık, içerik türü). body: gönderilecek mesajın içeriği (byte dizisi). cancellationToken: işlemi iptal etmek için kullanılan token.
            }
            finally
            {
                _kilit.Release();
            }
        }
        public async ValueTask DisposeAsync()//IAsyncDisposable arayüzü, nesnelerin asenkron olarak temizlenmesini sağlar. Bu, özellikle I/O işlemleri veya uzun süren görevler içeren nesneler için önemlidir.
        {
            if (_kanal is not null) await _kanal.DisposeAsync();
            if (_baglanti is not null) await _baglanti.DisposeAsync();
            _kilit.Dispose();
        }
    }
    
}
