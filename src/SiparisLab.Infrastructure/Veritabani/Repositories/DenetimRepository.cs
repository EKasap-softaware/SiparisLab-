using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Denetim;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class DenetimRepository : IDenetimRepository
{
    private readonly SiparisDbContext _db;

    public DenetimRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public async Task<Sayfa<DenetimKaydi>> SayfaGetirAsync(SayfaIstegi istek, CancellationToken ct = default)
    {
        var sorgu = _db.DenetimKayitlari.AsNoTracking().OrderByDescending(k => k.Tarih).ThenBy(k => k.Id);
        var toplam = await sorgu.CountAsync(ct);
        var ogeler = await sorgu.Skip(istek.Atlanacak).Take(istek.Boyut).ToListAsync(ct);
        return new Sayfa<DenetimKaydi>(ogeler, istek.No, istek.Boyut, toplam);
    }
}
