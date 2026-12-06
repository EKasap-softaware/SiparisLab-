using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Izinler;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class IzinRepository : IIzinRepository
{
    private readonly SiparisDbContext _db;

    public IzinRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public void Ekle(IzinTalebi izin) => _db.IzinTalepleri.Add(izin);

    public Task<IzinTalebi?> BulAsync(Guid id, CancellationToken ct = default)
        => _db.IzinTalepleri.FirstOrDefaultAsync(i => i.Id == id, ct);

    // İki aralık kesişir: biri diğeri bitmeden başlıyor VE diğeri başladıktan sonra bitiyorsa.
    public Task<bool> CakisanVarMiAsync(Guid personelId, DateOnly baslangic, DateOnly bitis, CancellationToken ct = default)
        => _db.IzinTalepleri.AnyAsync(i => i.PersonelId == personelId
            && i.Durum != IzinDurumu.Reddedildi
            && i.Baslangic <= bitis
            && i.Bitis >= baslangic, ct);

    public Task<List<IzinTalebi>> ListeleAsync(string? kullaniciId, IzinDurumu? durum, CancellationToken ct = default)
    {
        var sorgu = _db.IzinTalepleri.AsNoTracking();
        if (kullaniciId is not null)
            sorgu = sorgu.Where(i => i.KullaniciId == kullaniciId);
        if (durum is not null)
            sorgu = sorgu.Where(i => i.Durum == durum);
        return sorgu.OrderByDescending(i => i.OlusturmaTarihi).ToListAsync(ct);
    }
}
