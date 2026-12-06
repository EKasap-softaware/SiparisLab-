using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Bildirimler;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class BildirimRepository : IBildirimRepository
{
    private readonly SiparisDbContext _db;

    public BildirimRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public Task<List<Bildirim>> ListeleAsync(string aliciId, int enFazla, CancellationToken ct = default)
        => _db.Bildirimler
            .AsNoTracking()
            .Where(b => b.AliciId == aliciId)
            .OrderByDescending(b => b.OlusturmaTarihi)
            .Take(enFazla)
            .ToListAsync(ct);
}
