using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Departmanlar;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class DepartmanRepository : IDepartmanRepository
{
    private readonly SiparisDbContext _db;

    public DepartmanRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public void Ekle(Departman departman) => _db.Departmanlar.Add(departman);

    public Task<bool> VarMiAsync(Guid id, CancellationToken ct = default)
        => _db.Departmanlar.AnyAsync(d => d.Id == id, ct);

    // "Muhasebe" ile "muhasebe" aynı sayılır.
    public Task<bool> AdVarMiAsync(string ad, CancellationToken ct = default)
        => _db.Departmanlar.AnyAsync(d => d.Ad.ToLower() == ad.ToLower(), ct);

    public Task<List<Departman>> ListeleAsync(CancellationToken ct = default)
        => _db.Departmanlar.AsNoTracking().OrderBy(d => d.Ad).ToListAsync(ct);
}
