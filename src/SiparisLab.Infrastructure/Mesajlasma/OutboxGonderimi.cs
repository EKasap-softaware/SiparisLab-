using Microsoft.EntityFrameworkCore;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Mesajlasma;

// Outbox tablosundaki bekleyen mesajları RabbitMQ'ya gönderir. OutboxWorker bunu her 2 saniyede bir çağırır.
// Neden outbox? Sipariş kaydı ile "olay gönderildi" aynı anda garanti edilemez (veritabanı ve RabbitMQ ayrı sistemler).
// Çözüm: olay önce veritabanına, siparişle aynı kayıtta yazılır; buradaki sınıf sonradan gönderir.
public class OutboxGonderimi
{
    // Bir turda en fazla kaç mesaj gönderilsin (kuyruk çok şişerse veritabanı ve RabbitMQ yorulmasın).
    private const int GrupBoyu = 20;

    private readonly SiparisDbContext _db;
    private readonly RabbitMqOlayYayinlayici _yayinlayici;

    // db: outbox tablosuna erişim. yayinlayici: mesajı RabbitMQ'ya yazan sınıf.
    public OutboxGonderimi(SiparisDbContext db, RabbitMqOlayYayinlayici yayinlayici)
    {
        _db = db;
        _yayinlayici = yayinlayici;
    }

    // Gönderilen mesaj sayısını döner. Gönderdikten sonra, işaretlemeden çökülürse mesaj yeniden gider:
    // teslim "en az bir kez"dir, tekrarları tüketicideki idempotency karşılar.
    // ct: iptal belirteci (uygulama kapanırken turu keser).
    public async Task<int> BekleyenleriGonderAsync(CancellationToken ct = default)
    {
        // Henüz gönderilmemiş (GonderilmeTarihi boş) en eski 20 mesaj; sıra bozulmasın diye eskiden yeniye.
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
                // Mesajın Id'si hem MessageId olur hem de tüketicide "bu mesajı daha önce işledim mi?" anahtarıdır.
                await _yayinlayici.YayinlaAsync(mesaj.Tur, mesaj.Icerik, mesaj.Id.ToString(), ct);
                mesaj.GonderilmeTarihi = DateTime.UtcNow;
                mesaj.SonHata = null;
                gonderilen++;
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Başarısız: kaç kez denendiğini ve son hatayı (en fazla 500 karakter) kaydet, sonraki turda tekrar dene.
                mesaj.DenemeSayisi++;
                mesaj.SonHata = ex.Message.Length > 500 ? ex.Message[..500] : ex.Message;
                await _db.SaveChangesAsync(ct);
                break; // sunucu büyük olasılıkla kapalı; sırayı bozma, sonraki turda dene
            }

            // Her mesajdan sonra kaydet: çökülürse yalnızca son mesaj tekrar gider.
            await _db.SaveChangesAsync(ct);
        }

        return gonderilen;
    }
}
