using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure.Veritabani;

public class EfSiparisRepository : ISiparisYazici, ISiparisOkuyucu
{
    private readonly SiparisDbContext _db;

    public EfSiparisRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public async Task EkleAsync(Siparis siparis, CancellationToken ct = default)
    {
        _db.Siparisler.Add(siparis);
        await _db.SaveChangesAsync(ct);
    }

    public Task KaydetAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);

    // Sipariş IdIleGetirAsync ile okunmuş (izlenen) olmalı; xmin bu yüzden DELETE'te de kontrol edilir.
    public async Task SilAsync(Siparis siparis, CancellationToken ct = default)
    {
        _db.Siparisler.Remove(siparis);
        await _db.SaveChangesAsync(ct);
    }

    public Task<Siparis?> IdIleGetirAsync(Guid id, CancellationToken ct = default)
        => _db.Siparisler.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<List<Siparis>> ListeleAsync(SiparisDurumu? durum = null, string? musteriId = null, CancellationToken ct = default)
        => Filtrele(durum, musteriId).ToListAsync(ct);

    public async Task<Sayfa<Siparis>> SayfaGetirAsync(SiparisDurumu? durum, string? musteriId, SayfaIstegi istek, CancellationToken ct = default)
    {
        var sorgu = Filtrele(durum, musteriId);
        var toplam = await sorgu.CountAsync(ct);
        // Skip/Take SQL'de OFFSET/LIMIT olur: yalnızca istenen satırlar gelir.
        var ogeler = await sorgu.Skip(istek.Atlanacak).Take(istek.Boyut).ToListAsync(ct);
        return new Sayfa<Siparis>(ogeler, istek.No, istek.Boyut, toplam);
    }

    private IQueryable<Siparis> Filtrele(SiparisDurumu? durum, string? musteriId)
    {
        var sorgu = _db.Siparisler.AsNoTracking();

        if (musteriId is not null)
            sorgu = sorgu.Where(s => s.MusteriId == musteriId);

        if (durum is not null)
            sorgu = sorgu.Where(s => s.Durum == durum.Value);

        return sorgu.OrderByDescending(s => s.OlusturmaTarihi).ThenBy(s => s.Id);
    }
}
