using Microsoft.Extensions.Logging;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Bildirimler.OlayIsleyiciler;

// SiparisOlusturuldu olayını dinler (Worker kuyruktan okuyup buraya verir). RabbitMQ'yu bilmez.
public class SiparisOnayBildirimiHandler
{
    private readonly IBildirimGonderici _gonderici;
    private readonly IIslenenMesajKaydi _islenenler;
    private readonly YenidenDenemeAyarlari _ayarlar;
    private readonly ILogger<SiparisOnayBildirimiHandler> _log;

    public SiparisOnayBildirimiHandler(
        IBildirimGonderici gonderici, IIslenenMesajKaydi islenenler, YenidenDenemeAyarlari ayarlar,
        ILogger<SiparisOnayBildirimiHandler> log)
    {
        _gonderici = gonderici;
        _islenenler = islenenler;
        _ayarlar = ayarlar;
        _log = log;
    }

    public async Task IsleAsync(string mesajKimligi, SiparisOlusturuldu olay, CancellationToken ct = default)
    {
        _log.LogInformation("Sipariş oluşturuldu: {SiparisId}, müşteri {MusteriAdi}, tutar {Tutar}",
            olay.SiparisId, olay.MusteriAdi, olay.Tutar);

        // Bu mesaj daha önce işlendiyse tekrar yapma (aynı mesaj iki kez gelebilir).
        var anahtar = $"{mesajKimligi}:bildirim";
        if (await _islenenler.IslendiMiAsync(anahtar, ct))
            return;

        await DenemeliCalistirAsync(() => BildirimGonderAsync(olay, ct), ct);
        await _islenenler.IsaretleAsync(anahtar, ct);
    }

    private async Task BildirimGonderAsync(SiparisOlusturuldu olay, CancellationToken ct)
    {
        // Eski mesajlarda müşteri kimliği yok.
        if (string.IsNullOrWhiteSpace(olay.MusteriId))
        {
            _log.LogWarning("Müşteri kimliği olmayan mesaj, bildirim atlandı: {SiparisId}", olay.SiparisId);
            return;
        }

        var metin = $"{olay.Tutar:N2} TL tutarındaki siparişiniz alındı.";
        await _gonderici.GonderAsync(new Bildirim(olay.MusteriId, olay.SiparisId, metin), ct);
    }

    private async Task DenemeliCalistirAsync(Func<Task> is_, CancellationToken ct)
    {
        for (var deneme = 1; ; deneme++)
        {
            try
            {
                await is_();
                return;
            }
            // Son denemede hata yakalanmaz: yukarı çıkar, mesaj hata kuyruğuna gider.
            catch (Exception ex) when (ex is not OperationCanceledException && deneme < _ayarlar.DenemeSayisi)
            {
                await Task.Delay(_ayarlar.Bekleme * Math.Pow(2, deneme - 1), ct);
            }
        }
    }
}
