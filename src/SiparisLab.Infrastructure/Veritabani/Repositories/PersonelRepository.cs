using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class PersonelRepository : IPersonelRepository
{
    private readonly SiparisDbContext _db;

    public PersonelRepository(SiparisDbContext db)
    {
        _db = db;
    }

    public void Ekle(Personel personel) => _db.Personeller.Add(personel);

    public Task<Personel?> KullaniciyaGoreBulAsync(string kullaniciId, CancellationToken ct = default)
        => _db.Personeller.FirstOrDefaultAsync(p => p.KullaniciId == kullaniciId, ct);

    public Task<List<Personel>> ListeleAsync(CancellationToken ct = default)
        => _db.Personeller.AsNoTracking().OrderBy(p => p.AdSoyad).ToListAsync(ct);
}
