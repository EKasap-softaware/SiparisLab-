using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;

namespace SiparisLab.Application.Servisler;

public class SiparisSilmeServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly ISiparisYazici _yazici;
    private readonly IAktifKullanici _kullanici;

    public SiparisSilmeServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici, IAktifKullanici kullanici)
    {
        _okuyucu = okuyucu;
        _yazici = yazici;
        _kullanici = kullanici;
    }

    public async Task<bool> SilAsync(Guid id, CancellationToken ct = default)
    {
        // Önce yetki: müşteri bir siparişin var olup olmadığını silme denemesiyle öğrenemesin.
        if (!_kullanici.AdminMi)
            throw new YetkiHatasi("Sipariş silme yetkisi yalnızca yöneticidedir.");

        var siparis = await _okuyucu.IdIleGetirAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.SilinmeyiDogrula();   // kural ihlalinde DomainHatasi; silme hiç çağrılmaz
        await _yazici.SilAsync(siparis, ct);
        return true;
    }
}
