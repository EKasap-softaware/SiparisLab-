using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Application.Siparisler.Komutlar.SiparisOde;

public class SiparisOdeHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public SiparisOdeHandler(ISiparisRepository siparisler, IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    // false: sipariş yok ya da bu kişinin değil.
    public async Task<bool> IsleAsync(SiparisOdeKomutu komut, CancellationToken ct = default)
    {
        var siparis = await _siparisler.YonetilebilirBulAsync(komut.Id, _kullanici, ct);
        if (siparis is null)
            return false;

        siparis.Ode();
        await _kayit.SaveChangesAsync(ct);
        return true;
    }
}
