using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;

namespace SiparisLab.Application.Servisler;

public class SiparisIptalServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly ISiparisYazici _yazici;
    private readonly IAktifKullanici _kullanici;

    public SiparisIptalServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici, IAktifKullanici kullanici)
    {
        _okuyucu = okuyucu;
        _yazici = yazici;
        _kullanici = kullanici;
    }

    public async Task<bool> IptalEtAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await _okuyucu.IdIleGetirAsync(id, ct);
        if (siparis is null || !_kullanici.SiparisiYonetebilir(siparis))
            return false;

        siparis.IptalEt();
        await _yazici.KaydetAsync(ct);
        return true;
    }
}
