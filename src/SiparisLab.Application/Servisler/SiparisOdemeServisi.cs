using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;

namespace SiparisLab.Application.Servisler;

public class SiparisOdemeServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly ISiparisYazici _yazici;
    private readonly IAktifKullanici _kullanici;

    public SiparisOdemeServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici, IAktifKullanici kullanici)
    {
        _okuyucu = okuyucu;
        _yazici = yazici;
        _kullanici = kullanici;
    }

    public async Task<bool> OdeAsync(Guid siparisId, CancellationToken ct)
    {
        var siparis = await _okuyucu.IdIleGetirAsync(siparisId, ct);
        if (siparis is null || !_kullanici.SiparisiYonetebilir(siparis))
            return false;   // başkasının siparişi de "bulunamadı" sayılır

        siparis.Ode();
        await _yazici.KaydetAsync(ct);
        return true;
    }
}
