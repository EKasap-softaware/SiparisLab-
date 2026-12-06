using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Bildirimler;

// Site içi bildirim: veritabanına yazar, Web "Bildirimlerim" sayfasında gösterir.
public class SiteIciBildirimGonderici : IBildirimGonderici
{
    private readonly SiparisDbContext _db;

    public SiteIciBildirimGonderici(SiparisDbContext db)
    {
        _db = db;
    }

    public async Task GonderAsync(Bildirim bildirim, CancellationToken ct = default)
    {
        // Aynı mesaj ikinci kez gelirse aynı konu (sipariş ya da izin) için ikinci bildirim yazılmaz.
        if (await _db.Bildirimler.AnyAsync(
                b => b.SiparisId == bildirim.SiparisId && b.IzinTalebiId == bildirim.IzinTalebiId, ct))
            return;

        // Mesaj kuyrukta beklerken konu silinmiş olabilir.
        var konuVar = bildirim.SiparisId is { } siparisId
            ? await _db.Siparisler.AnyAsync(s => s.Id == siparisId, ct)
            : await _db.IzinTalepleri.AnyAsync(i => i.Id == bildirim.IzinTalebiId, ct);
        if (!konuVar)
            return;

        _db.Bildirimler.Add(bildirim);
        try
        {
            await _db.SaveChangesAsync(ct);
        }
        catch
        {
            // Kaydedilemeyen nesne listede kalmasın; yeniden denemede iki kez yazılmasın.
            _db.Entry(bildirim).State = EntityState.Detached;
            throw;
        }
    }
}
