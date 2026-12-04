using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class SiparisRepository : ISiparisRepository
{
    private readonly SiparisDbContext _db;

    public SiparisRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public void Ekle(Siparis siparis) => _db.Siparisler.Add(siparis);

    public void Sil(Siparis siparis) => _db.Siparisler.Remove(siparis);

    public Task<Siparis?> BulAsync(Guid id, CancellationToken ct = default)
        => _db.Siparisler.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<List<Siparis>> ListeleAsync(string? musteriId, SiparisDurumu? durum, CancellationToken ct = default)
        => Filtrele(musteriId, durum).ToListAsync(ct);

    public async Task<Sayfa<Siparis>> SayfaGetirAsync(
        string? musteriId, SiparisDurumu? durum, SayfaIstegi istek, CancellationToken ct = default)
    {
        var sorgu = Filtrele(musteriId, durum);
        var toplam = await sorgu.CountAsync(ct);
        // Skip/Take SQL'de OFFSET/LIMIT olur: yalnızca istenen satırlar gelir.
        var ogeler = await sorgu.Skip(istek.Atlanacak).Take(istek.Boyut).ToListAsync(ct);
        return new Sayfa<Siparis>(ogeler, istek.No, istek.Boyut, toplam);
    }

    // En yeni üstte.
    private IQueryable<Siparis> Filtrele(string? musteriId, SiparisDurumu? durum)
    {
        var sorgu = _db.Siparisler.AsNoTracking();

        if (musteriId is not null)
            sorgu = sorgu.Where(s => s.MusteriId == musteriId);

        if (durum is not null)
            sorgu = sorgu.Where(s => s.Durum == durum.Value);

        return sorgu.OrderByDescending(s => s.OlusturmaTarihi).ThenBy(s => s.Id);
    }
}
