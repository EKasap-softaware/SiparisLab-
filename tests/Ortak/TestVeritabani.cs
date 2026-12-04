using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Tests.Ortak;

// Bellek içi veritabanı. Aynı adla açılan bağlamlar aynı veriyi görür; testler birbirini etkilemez.
internal class TestVeritabani
{
    private readonly string _ad = Guid.NewGuid().ToString();

    public SiparisDbContext Baglam(params IInterceptor[] araya)
        => new(new DbContextOptionsBuilder<SiparisDbContext>().UseInMemoryDatabase(_ad).AddInterceptors(araya).Options);

    public async Task<Siparis> SiparisEkleAsync(
        string musteriId = SahteKullanici.MusteriId, decimal tutar = 10m, string ad = "Ali Veli", Action<Siparis>? hazirla = null)
    {
        var siparis = new Siparis(musteriId, ad, tutar);
        hazirla?.Invoke(siparis);
        await using var db = Baglam();
        db.Siparisler.Add(siparis);
        await db.SaveChangesAsync();
        return siparis;
    }
}
