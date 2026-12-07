using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SiparisLab.Application.Bildirimler;
using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Siparisler.Olaylar;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

// Kuyruktaki olay mesajlarını (sipariş oluşturuldu, izin sonuçlandı) okur, bildirim servisine verir (tüketici tarafı).
// Worker uygulaması açıkken arka planda sürekli çalışır.
public class BildirimWorker : BackgroundService
{
    private readonly RabbitMqAyarlari _ayarlar;
    private readonly IServiceScopeFactory _kapsamlar;
    private readonly ILogger<BildirimWorker> _log;

    // ayarlar: RabbitMQ adresi, kullanıcı bilgisi ve kuyruk adları.
    // kapsamlar: her mesaj için ayrı kapsam açmak için (servisler ve DbContext kapsamlıdır).
    // log: bilgi ve hata kayıtları.
    public BildirimWorker(
        RabbitMqAyarlari ayarlar,
        IServiceScopeFactory kapsamlar,
        ILogger<BildirimWorker> log)
    {
        _ayarlar = ayarlar;
        _kapsamlar = kapsamlar;
        _log = log;
    }

    // Bağlanamayınca kaç saniye sonra tekrar denensin.
    private static readonly TimeSpan YenidenBaglanmaAraligi = TimeSpan.FromSeconds(5);

    // BackgroundService'in giriş noktası. RabbitMQ açılışta kapalıysa servis ölmez, açılana kadar tekrar dener.
    // (Bağlantı kurulduktan SONRAKİ kopmaları RabbitMQ.Client kütüphanesi kendisi toparlar.)
    // durdur: uygulama kapanırken iptal edilir.
    protected override async Task ExecuteAsync(CancellationToken durdur)
    {
        while (!durdur.IsCancellationRequested)
        {
            try
            {
                await DinleAsync(durdur);
            }
            catch (Exception hata) when (!durdur.IsCancellationRequested)
            {
                _log.LogError(hata, "RabbitMQ'ya bağlanılamadı, {Saniye} saniye sonra tekrar denenecek.",
                    YenidenBaglanmaAraligi.TotalSeconds);
                await Task.Delay(YenidenBaglanmaAraligi, durdur);
            }
        }
    }

    // Bağlanır, kuyruğu dinlemeye başlar ve uygulama kapanana kadar bekler.
    private async Task DinleAsync(CancellationToken durdur)
    {
        // Bağlantı (programla RabbitMQ arasındaki hat) ve kanal (hat içindeki iş yolu).
        await using var baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(durdur);
        await using var kanal = await baglanti.CreateChannelAsync(cancellationToken: durdur);
        await RabbitMqKurulum.KuyruklariKurAsync(kanal, _ayarlar, durdur);

        // Aynı anda tek mesaj: onaylanmadan yenisi gelmez.
        // prefetchSize: 0   -> mesaj boyutuna sınır yok.
        // prefetchCount: 1  -> onaylanmamış en fazla 1 mesaj taşınır.
        // global: false     -> sınır yalnızca bu tüketici için.
        await kanal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: durdur);

        // Tüketici: kuyruğa her mesaj düştüğünde aşağıdaki işleyici çalışır.
        // _  : mesajı gönderen nesne (kullanılmıyor).
        // ea : gelen mesajın kendisi (ea.Body: içerik, ea.BasicProperties: tür ve kimlik, ea.DeliveryTag: onay numarası).
        var tuketici = new AsyncEventingBasicConsumer(kanal);
        tuketici.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                using var kapsam = _kapsamlar.CreateScope();
                var servisler = kapsam.ServiceProvider;

                // Mesajın türüne göre doğru metot. Türü yazmayan eski mesajlar sipariş mesajıdır.
                switch (ea.BasicProperties.Type)
                {
                    case null or "" or nameof(SiparisOlusturuldu):
                        var siparis = Oku<SiparisOlusturuldu>(ea.Body.Span);
                        // Kimliksiz (eski) mesajlarda sipariş numarası kimlik yerine geçer.
                        await servisler.GetRequiredService<OlayBildirimService>()
                            .SiparisOlusturulduAsync(ea.BasicProperties.MessageId ?? siparis.SiparisId.ToString(), siparis, durdur);
                        break;
                    case nameof(IzinSonuclandi):
                        var izin = Oku<IzinSonuclandi>(ea.Body.Span);
                        await servisler.GetRequiredService<OlayBildirimService>()
                            .IzinSonuclandiAsync(ea.BasicProperties.MessageId ?? izin.IzinId.ToString(), izin, durdur);
                        break;
                    default:
                        throw new InvalidOperationException($"Bilinmeyen mesaj türü: {ea.BasicProperties.Type}");
                }

                // Onayı işler bitince biz veririz: Worker çökerse mesaj kuyrukta kalır.
                // deliveryTag: hangi mesajı onayladığımız. multiple: false -> yalnızca bu mesaj.
                await kanal.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch (OperationCanceledException) when (durdur.IsCancellationRequested)
            {
                // Kapanıyoruz: onay vermiyoruz, mesaj kuyruğa geri döner.
            }
            catch (Exception hata)
            {
                _log.LogError(hata, "Mesaj işlenemedi, hata kuyruğuna gönderiliyor.");
                // requeue: false -> mesaj aynı kuyrukta sonsuza dek dönmez, dead-letter kuyruğuna gider.
                await kanal.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);
            }
        };

        // Dinlemeye başla. queue: dinlenecek kuyruk. autoAck: false -> mesaj otomatik onaylanmaz, biz onaylarız.
        // consumer: yukarıdaki tüketici.
        await kanal.BasicConsumeAsync(_ayarlar.Kuyruk, autoAck: false, consumer: tuketici, cancellationToken: durdur);

        await Task.Delay(Timeout.Infinite, durdur); // servisi canlı tutar
    }

    // Mesaj gövdesindeki JSON baytlarını olay nesnesine çevirir. Boşsa hata fırlatır (mesaj hata kuyruğuna gider).
    // T: olayın türü (SiparisOlusturuldu, IzinSonuclandi). govde: mesajın ham baytları.
    private static T Oku<T>(ReadOnlySpan<byte> govde)
        => JsonSerializer.Deserialize<T>(govde) ?? throw new InvalidOperationException("Mesaj boş.");
}
