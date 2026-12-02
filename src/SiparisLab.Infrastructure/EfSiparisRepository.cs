// src/SiparisLab.Infrastructure/EfSiparisRepository.cs
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure;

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
    {
        var sorgu = _db.Siparisler.AsNoTracking();

        if (musteriId is not null)
            sorgu = sorgu.Where(s => s.MusteriId == musteriId);

        if (durum is not null)
            sorgu = sorgu.Where(s => s.Durum == durum.Value);

        return sorgu.OrderByDescending(s => s.OlusturmaTarihi).ToListAsync(ct);
    }
}