using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;

namespace SiparisLab.Application.Servisler;

// Gelen bir olayı bütün işleyicilere dağıtır; tekrar deneme ve idempotency burada, RabbitMQ'dan bağımsız.
public class SiparisOlayIsleyicisi
{
    private readonly IEnumerable<ISiparisOlusturulduIsleyici> _isleyiciler;
    private readonly IIslenenMesajKaydi _kayit;
    private readonly YenidenDenemeAyarlari _ayarlar;

    public SiparisOlayIsleyicisi(
        IEnumerable<ISiparisOlusturulduIsleyici> isleyiciler, IIslenenMesajKaydi kayit, YenidenDenemeAyarlari ayarlar)
    {
        _isleyiciler = isleyiciler;
        _kayit = kayit;
        _ayarlar = ayarlar;
    }

    public async Task IsleAsync(string mesajKimligi, SiparisOlusturuldu olay, CancellationToken ct = default)
    {
        foreach (var isleyici in _isleyiciler)
        {
            // Anahtar işleyici başına: biri başarılı olup diğeri patlarsa yeniden gelişte başarılı olan tekrarlanmaz.
            var anahtar = $"{mesajKimligi}:{isleyici.GetType().Name}";
            if (await _kayit.IslendiMiAsync(anahtar, ct))
                continue;

            await DenemeliCalistirAsync(isleyici, olay, ct);
            await _kayit.IsaretleAsync(anahtar, ct);
        }
    }

    private async Task DenemeliCalistirAsync(ISiparisOlusturulduIsleyici isleyici, SiparisOlusturuldu olay, CancellationToken ct)
    {
        for (var deneme = 1; ; deneme++)
        {
            try
            {
                await isleyici.IsleAsync(olay, ct);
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
