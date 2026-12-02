using System.Text.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

public class SiparisOlayiTuketici : BackgroundService
{
    private readonly RabbitMqAyarlari _ayarlar;
    private readonly IEnumerable<ISiparisOlusturulduIsleyici> _isleyiciler;
    private readonly ILogger<SiparisOlayiTuketici> _log;

    public SiparisOlayiTuketici(
        RabbitMqAyarlari ayarlar,
        IEnumerable<ISiparisOlusturulduIsleyici> isleyiciler,//kayıtlı tüm uygulamaları liste olarak vericek
        ILogger<SiparisOlayiTuketici> log)
    {
        _ayarlar = ayarlar;
        _isleyiciler = isleyiciler;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken durdur)
    {
        await using var baglanti = await RabbitMqKurulum.FabrikaOlustur(_ayarlar).CreateConnectionAsync(durdur);
        await using var kanal = await baglanti.CreateChannelAsync(cancellationToken: durdur);
        await RabbitMqKurulum.KuyruklariKurAsync(kanal, _ayarlar, durdur);

        await kanal.BasicQosAsync(prefetchSize: 0, prefetchCount: 1, global: false, cancellationToken: durdur);

        var tuketici = new AsyncEventingBasicConsumer(kanal);//kuyruktan mesajları alacak olan
        tuketici.ReceivedAsync += async (_, ea) =>
        {
            try
            {
                var olay = JsonSerializer.Deserialize<SiparisOlusturuldu>(ea.Body.Span)//mesjaı byte a çeviir rabbitmq öyle kabül eder.
                    ?? throw new InvalidOperationException("Mesaj boş.");

                foreach (var isleyici in _isleyiciler)
                    await isleyici.IsleAsync(olay, durdur);

               await kanal.BasicAckAsync(ea.DeliveryTag, multiple: false);//worker çökerse silinirse mesaj kaybolur ack yı biz veriyoruz demek false multiple true olması tüm oanylanmayan mesajları siler.
            }
            catch (Exception hata)
            {
                _log.LogError(hata, "Mesaj işlenemedi.");
                await kanal.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);//hata olursa emsajı kuyruğa koyar.mesaj işlenmemesi için biz istiyoruz. false multiple true olması tüm oanylanmayan mesajları siler.
            }
        };

        await kanal.BasicConsumeAsync(_ayarlar.Kuyruk, autoAck: false, consumer: tuketici, cancellationToken: durdur);

        await Task.Delay(Timeout.Infinite, durdur);//workerı canlı tutmak için var.
    }
}