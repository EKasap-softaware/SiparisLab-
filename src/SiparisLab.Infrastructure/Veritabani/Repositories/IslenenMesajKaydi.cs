using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Infrastructure.Veritabani.Repositories;

public class IslenenMesajKaydi : IIslenenMesajKaydi
{
    private readonly SiparisDbContext _db;

    public IslenenMesajKaydi(SiparisDbContext db)
    {
        _db = db;
    }

    public Task<bool> IslendiMiAsync(string anahtar, CancellationToken ct = default)
        => _db.IslenenMesajlar.AnyAsync(m => m.Anahtar == anahtar, ct);

    public async Task IsaretleAsync(string anahtar, CancellationToken ct = default)
    {
        _db.IslenenMesajlar.Add(new IslenenMesaj { Anahtar = anahtar, Tarih = DateTime.UtcNow });
        await _db.SaveChangesAsync(ct);
    }
}
