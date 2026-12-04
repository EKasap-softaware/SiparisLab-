using System.Text.Json;
using RabbitMQ.Client;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Infrastructure.Mesajlasma;

public class RabbitMqOlayYayinlayici : IAsyncDisposable
{
    private readonly RabbitMqAyarlari _ayarlar;
    private readonly SemaphoreSlim _kilit = new(1, 1);// SemaphoreSlim, aynı anda yalnızca bir iş parçacığının belirli bir kod bloğunu çalıştırmasına izin verir. Bu, çoklu iş parçacıkları arasında kaynaklara erişimi senkronize etmek için kullanılır.Yani kanala 2 tani tgred aynı and akullanamaz.
    private IConnection? _baglanti;
    private IChannel? _kanal;
    public RabbitMqOlayYayinlayici(RabbitMqAyarlari ayarlar)
    {
        _ayarlar = ayarlar;

    }
    // mesajKimligi: aynı olay yeniden gönderilirse tüketici tanır. Dönüş, sunucu mesajı onayladıktan sonradır.
    // virtual: testte RabbitMQ olmadan taklit edilebilsin.
    public virtual async Task YayinlaAsync(SiparisOlusturuldu olay, string mesajKimligi, CancellationToken ct = default)
    {
        await _kilit.WaitAsync(ct);//SemaphoreSlim, aynı anda yalnızca bir iş parçacığının belirli bir kod bloğunu çalıştırmasına izin verir. Bu, çoklu iş parçacıkları arasında kaynaklara erişimi senkronize etmek için kullanılır.Yani kanala 2 tane thread aynı anda kullanamaz.
        try
        {
            if (_kanal is not { IsOpen: true })
            {
                _baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(ct);
                // Publisher confirm: BasicPublishAsync sunucu mesajı aldığını onaylayana kadar bekler, reddederse hata fırlatır.
                _kanal = await _baglanti.CreateChannelAsync(
                    new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), ct);
                await RabbitMqKurulum.KuyruklariKurAsync(_kanal, _ayarlar, ct);

            }
            var govde = JsonSerializer.SerializeToUtf8Bytes(olay);//olay nesnesini jsona çevirip byte dizisine dönüştürüyor. RabbitMQ mesajları byte dizisi olarak gönderir.
            var ozellikler = new BasicProperties { Persistent = true, ContentType = "application/json", MessageId = mesajKimligi };//mesjaların etiketlerini diske yazar sunucununn çökme ihtimaline karşılık. Persistent = true: mesaj diske yazılır. durable kuyrukla birlikte RabbitMQ yeniden başlasa da kalır.
            await _kanal.BasicPublishAsync(exchange: "", routingKey: _ayarlar.Kuyruk, mandatory: true, basicProperties: ozellikler, body: govde, cancellationToken: ct);//BasicPublishAsync, RabbitMQ'ya mesaj göndermek için kullanılır. exchange: mesajın gönderileceği değişim (exchange) adı. routingKey: mesajın yönlendirileceği kuyruk adı. mandatory: true, kuyruk yoksa mesaj geri döner ve hata fırlatılır. basicProperties: mesajın özellikleri (örneğin kalıcılık, içerik türü). body: gönderilecek mesajın içeriği (byte dizisi). cancellationToken: işlemi iptal etmek için kullanılan token.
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

