using System.Text;
using RabbitMQ.Client;

namespace SiparisLab.Infrastructure.Mesajlasma;

public class RabbitMqOlayYayinlayici : IAsyncDisposable
{
    private readonly RabbitMqAyarlari _ayarlar;
    // Kanala aynı anda iki iş parçacığı yazamaz: kilit tek tek geçirir.
    private readonly SemaphoreSlim _kilit = new(1, 1);
    private IConnection? _baglanti;
    private IChannel? _kanal;

    public RabbitMqOlayYayinlayici(RabbitMqAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
    }

    // mesajKimligi: aynı olay yeniden gönderilirse tüketici tanır. Dönüş, sunucu mesajı onayladıktan sonradır.
    // virtual: testte RabbitMQ olmadan taklit edilebilsin.
    public virtual async Task YayinlaAsync(string? tur, string icerik, string mesajKimligi, CancellationToken ct = default)
    {
        await _kilit.WaitAsync(ct);
        try
        {
            var kanal = await KanaliHazirlaAsync(ct);

            // Persistent + durable kuyruk: RabbitMQ yeniden başlasa da mesaj kalır.
            var ozellikler = new BasicProperties { Persistent = true, ContentType = "application/json", MessageId = mesajKimligi };
            if (tur is not null)
                ozellikler.Type = tur;   // tüketici hangi olay olduğunu buradan anlar

            // mandatory: kuyruk yoksa mesaj sessizce kaybolmaz, hata fırlatılır.
            await kanal.BasicPublishAsync(
                exchange: "", routingKey: _ayarlar.Kuyruk, mandatory: true,
                basicProperties: ozellikler, body: Encoding.UTF8.GetBytes(icerik), cancellationToken: ct);
        }
        finally
        {
            _kilit.Release();
        }
    }

    private async Task<IChannel> KanaliHazirlaAsync(CancellationToken ct)
    {
        if (_kanal is { IsOpen: true })
            return _kanal;

        _baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(ct);
        // Publisher confirm: yayın, sunucu mesajı aldığını onaylayana kadar bekler.
        _kanal = await _baglanti.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), ct);
        await RabbitMqKurulum.KuyruklariKurAsync(_kanal, _ayarlar, ct);
        return _kanal;
    }

    public async ValueTask DisposeAsync()
    {
        if (_kanal is not null) await _kanal.DisposeAsync();
        if (_baglanti is not null) await _baglanti.DisposeAsync();
        _kilit.Dispose();
    }
}
