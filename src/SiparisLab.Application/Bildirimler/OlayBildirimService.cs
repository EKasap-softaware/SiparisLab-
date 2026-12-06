using Microsoft.Extensions.Logging;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Bildirimler;

// Worker tarafı: kuyruktan gelen olayı bildirime çevirir. RabbitMQ'yu bilmez.
public class OlayBildirimService
{
    private readonly IBildirimGonderici _gonderici;
    private readonly IIslenenMesajKaydi _islenenler;
    private readonly YenidenDenemeAyarlari _ayarlar;
    private readonly ILogger<OlayBildirimService> _log;

    public OlayBildirimService(
        IBildirimGonderici gonderici, IIslenenMesajKaydi islenenler, YenidenDenemeAyarlari ayarlar,
        ILogger<OlayBildirimService> log)
    {
        _gonderici = gonderici;
        _islenenler = islenenler;
        _ayarlar = ayarlar;
        _log = log;
    }

    public Task SiparisOlusturulduAsync(string mesajKimligi, SiparisOlusturuldu olay, CancellationToken ct = default)
    {
        _log.LogInformation("Sipariş oluşturuldu: {SiparisId}, müşteri {MusteriAdi}, tutar {Tutar}",
            olay.SiparisId, olay.MusteriAdi, olay.Tutar);

        // Eski mesajlarda müşteri kimliği yok: gönderilecek kimse yok.
        var bildirim = string.IsNullOrWhiteSpace(olay.MusteriId)
            ? null
            : new Bildirim(olay.MusteriId, olay.SiparisId, $"{olay.Tutar:N2} TL tutarındaki siparişiniz alındı.");

        return BirKezGonderAsync(mesajKimligi, bildirim, ct);
    }

    public Task IzinSonuclandiAsync(string mesajKimligi, IzinSonuclandi olay, CancellationToken ct = default)
    {
        _log.LogInformation("İzin sonuçlandı: {IzinId}, onaylandı: {Onaylandi}", olay.IzinId, olay.Onaylandi);

        var sonuc = olay.Onaylandi ? "onaylandı" : "reddedildi";
        var metin = $"{olay.Baslangic:dd.MM.yyyy} - {olay.Bitis:dd.MM.yyyy} tarihli izin talebiniz {sonuc}.";

        return BirKezGonderAsync(mesajKimligi, Bildirim.IzinIcin(olay.KullaniciId, olay.IzinId, metin), ct);
    }

    // Aynı mesaj iki kez gelirse iş tekrarlanmaz; geçici hatada yeniden denenir.
    private async Task BirKezGonderAsync(string mesajKimligi, Bildirim? bildirim, CancellationToken ct)
    {
        var anahtar = $"{mesajKimligi}:bildirim";
        if (await _islenenler.IslendiMiAsync(anahtar, ct))
            return;

        if (bildirim is not null)
            await DenemeliGonderAsync(bildirim, ct);

        await _islenenler.IsaretleAsync(anahtar, ct);
    }

    private async Task DenemeliGonderAsync(Bildirim bildirim, CancellationToken ct)
    {
        for (var deneme = 1; ; deneme++)
        {
            try
            {
                await _gonderici.GonderAsync(bildirim, ct);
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
