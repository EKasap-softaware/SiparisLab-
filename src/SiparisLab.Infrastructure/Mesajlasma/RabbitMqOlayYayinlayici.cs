using System.Text;
using RabbitMQ.Client;

namespace SiparisLab.Infrastructure.Mesajlasma;

// Olayı RabbitMQ kuyruğuna gönderen sınıf (yayıncı). Yalnızca OutboxGonderimi kullanır.
// Uygulama boyunca tek örnek (singleton) yaşar: bağlantıyı bir kez açar, açık kaldığı sürece yeniden kullanır.
public class RabbitMqOlayYayinlayici : IAsyncDisposable
{
    private readonly RabbitMqAyarlari _ayarlar;
    // Kanala aynı anda iki iş parçacığı yazamaz: kilit tek tek geçirir.
    private readonly SemaphoreSlim _kilit = new(1, 1);
    private IConnection? _baglanti;
    private IChannel? _kanal;

    // ayarlar: RabbitMQ adresi, kullanıcı bilgisi ve kuyruk adı.
    public RabbitMqOlayYayinlayici(RabbitMqAyarlari ayarlar)
    {
        _ayarlar = ayarlar;
    }

    // Bir olayı kuyruğa yazar. Dönüş, sunucu mesajı aldığını onayladıktan sonradır; onaylamazsa hata fırlatır.
    // tur: olayın sınıf adı ("SiparisOlusturuldu", "IzinSonuclandi"). Mesajın Type alanına yazılır,
    //      tüketici (BildirimWorker) hangi olay olduğunu buradan anlar. null: eski, türsüz mesaj.
    // icerik: olayın JSON metni.
    // mesajKimligi: mesajın benzersiz numarası (outbox kaydının Id'si). Aynı mesaj iki kez gelirse tüketici tanır.
    // ct: iptal belirteci.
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

            // exchange: ""        -> varsayılan exchange; mesaj routingKey ile aynı adlı kuyruğa gider.
            // routingKey          -> hedef kuyruğun adı.
            // mandatory: true     -> kuyruk yoksa mesaj sessizce kaybolmaz, hata fırlatılır.
            // basicProperties     -> kalıcılık, içerik türü, mesaj kimliği ve tür.
            // body                -> JSON metninin UTF-8 baytları.
            await kanal.BasicPublishAsync(
                exchange: "", routingKey: _ayarlar.Kuyruk, mandatory: true,
                basicProperties: ozellikler, body: Encoding.UTF8.GetBytes(icerik), cancellationToken: ct);
        }
        finally
        {
            _kilit.Release();
        }
    }

    // Açık bir kanal varsa onu verir; yoksa (ilk çağrı ya da bağlantı koptuysa) bağlantıyı ve kanalı yeniden kurar.
    // ct: iptal belirteci.
    private async Task<IChannel> KanaliHazirlaAsync(CancellationToken ct)
    {
        if (_kanal is { IsOpen: true })
            return _kanal;

        // Kopmuş eski kanal ve bağlantı varsa önce kapat: aksi halde her yeniden kurulumda soket ve bellek sızar.
        if (_kanal is not null) await _kanal.DisposeAsync();
        if (_baglanti is not null) await _baglanti.DisposeAsync();

        _baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(ct);
        // Publisher confirm: yayın, sunucu mesajı aldığını onaylayana kadar bekler.
        // (publisherConfirmationsEnabled: sunucudan onay iste, ...TrackingEnabled: onayı kütüphane takip etsin.)
        _kanal = await _baglanti.CreateChannelAsync(
            new CreateChannelOptions(publisherConfirmationsEnabled: true, publisherConfirmationTrackingEnabled: true), ct);
        await RabbitMqKurulum.KuyruklariKurAsync(_kanal, _ayarlar, ct);
        return _kanal;
    }

    // Uygulama kapanırken kanalı ve bağlantıyı düzgünce kapatır.
    public async ValueTask DisposeAsync()
    {
        if (_kanal is not null) await _kanal.DisposeAsync();
        if (_baglanti is not null) await _baglanti.DisposeAsync();
        _kilit.Dispose();
    }
}
