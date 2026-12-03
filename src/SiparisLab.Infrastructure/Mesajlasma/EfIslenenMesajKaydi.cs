using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Mesajlasma;

public class EfIslenenMesajKaydi : IIslenenMesajKaydi
{
    private readonly SiparisDbContext _db;

    public EfIslenenMesajKaydi(SiparisDbContext db) => _db = db;

    public Task<bool> IslendiMiAsync(string anahtar, CancellationToken ct = default)
        => _db.IslenenMesajlar.AnyAsync(m => m.Anahtar == anahtar, ct);

    public async Task IsaretleAsync(string anahtar, CancellationToken ct = default)
    {
        _db.IslenenMesajlar.Add(new IslenenMesaj { Anahtar = anahtar, Tarih = DateTime.UtcNow });
        await _db.SaveChangesAsync(ct);
    }
}
