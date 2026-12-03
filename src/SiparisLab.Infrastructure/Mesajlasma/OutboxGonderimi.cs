using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Mesajlasma;

public class OutboxGonderimi
{
    private const int GrupBoyu = 20;

    private readonly SiparisDbContext _db;
    private readonly ISiparisOlayYayinlayici _yayinlayici;

    public OutboxGonderimi(SiparisDbContext db, ISiparisOlayYayinlayici yayinlayici)
    {
        _db = db;
        _yayinlayici = yayinlayici;
    }

    // Gönderilen mesaj sayısını döner. Gönderdikten sonra, işaretlemeden çökülürse mesaj yeniden gider:
    // teslim "en az bir kez"dir, tekrarları tüketicideki idempotency karşılar.
    public async Task<int> BekleyenleriGonderAsync(CancellationToken ct = default)
    {
        var bekleyenler = await _db.OutboxMesajlari
            .Where(m => m.GonderilmeTarihi == null)
            .OrderBy(m => m.OlusturmaTarihi)
            .Take(GrupBoyu)
            .ToListAsync(ct);

        var gonderilen = 0;
        foreach (var mesaj in bekleyenler)
        {
            try
            {
                var olay = JsonSerializer.Deserialize<SiparisOlusturuldu>(mesaj.Icerik)
                    ?? throw new InvalidOperationException("Outbox içeriği boş.");
                await _yayinlayici.YayinlaAsync(olay, mesaj.Id.ToString(), ct);
                mesaj.GonderilmeTarihi = DateTime.UtcNow;
                mesaj.SonHata = null;
                gonderilen++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                mesaj.DenemeSayisi++;
                mesaj.SonHata = ex.Message.Length > 500 ? ex.Message[..500] : ex.Message;
                await _db.SaveChangesAsync(ct);
                break; // sunucu büyük olasılıkla kapalı; sırayı bozma, sonraki turda dene
            }

            await _db.SaveChangesAsync(ct);
        }

        return gonderilen;
    }
}
