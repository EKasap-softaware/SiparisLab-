using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SiparisLab.Application.Bildirimler;
using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Siparisler.Olaylar;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

// Kuyruktaki olay mesajlarını (sipariş oluşturuldu, izin sonuçlandı) okur, bildirim servisine verir.
public class BildirimWorker : BackgroundService
{
    private readonly RabbitMqAyarlari _ayarlar;
    private readonly IServiceScopeFactory _kapsamlar;
    private readonly ILogger<BildirimWorker> _log;

    public BildirimWorker(
        RabbitMqAyarlari ayarlar,
        IServiceScopeFactory kapsamlar,
        ILogger<BildirimWorker> log)
    {
        _ayarlar = ayarlar;
        _kapsamlar = kapsamlar;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken durdur)
    {
        await using var baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(durdur);
        await using var kanal = await baglanti.CreateChannelAsync(cancellationToken: durdur);
        await RabbitMqKurulum.KuyruklariKurAsync(kanal, _ayarlar, durdur);

        // Aynı anda tek mesaj: onaylanmadan yenisi gelmez.
        await kanal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: durdur);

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

        await kanal.BasicConsumeAsync(_ayarlar.Kuyruk, autoAck: false, consumer: tuketici, cancellationToken: durdur);

        await Task.Delay(Timeout.Infinite, durdur); // servisi canlı tutar
    }

    private static T Oku<T>(ReadOnlySpan<byte> govde)
        => JsonSerializer.Deserialize<T>(govde) ?? throw new InvalidOperationException("Mesaj boş.");
}
