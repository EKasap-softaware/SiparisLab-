using Microsoft.EntityFrameworkCore;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Mesajlasma;

// Outbox ve "işlenen mesajlar" tabloları sınırsız büyümesin diye eski kayıtları siler. TemizlikWorker çağırır.
public class MesajTemizligi
{
    // Bu süreden eski kayıtlar silinir. İz sürmek ve tekrar gelen mesajı tanımak için yeterince uzun.
    public static readonly TimeSpan SaklamaSuresi = TimeSpan.FromDays(30);

    private readonly SiparisDbContext _db;

    public MesajTemizligi(SiparisDbContext db)
    {
        _db = db;
    }

    // Silinen kayıt sayısını döner. Gönderilmemiş outbox mesajı ne kadar eski olursa olsun SİLİNMEZ.
    public async Task<int> EskileriSilAsync(CancellationToken ct = default)
    {
        var sinir = DateTime.UtcNow - SaklamaSuresi;

        // ExecuteDeleteAsync: kayıtları belleğe çekmeden tek DELETE sorgusuyla siler.
        var silinen = await _db.OutboxMesajlari
            .Where(m => m.GonderilmeTarihi != null && m.GonderilmeTarihi < sinir)
            .ExecuteDeleteAsync(ct);
        silinen += await _db.IslenenMesajlar
            .Where(m => m.Tarih < sinir)
            .ExecuteDeleteAsync(ct);

        return silinen;
    }
}
