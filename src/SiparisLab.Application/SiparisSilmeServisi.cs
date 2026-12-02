// src/SiparisLab.Application/SiparisSilmeServisi.cs
namespace SiparisLab.Application;

public class SiparisSilmeServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly ISiparisYazici _yazici;

    public SiparisSilmeServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici)
    {
        _okuyucu = okuyucu;
        _yazici = yazici;
    }

    public async Task<bool> SilAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await _okuyucu.IdIleGetirAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.SilinmeyiDogrula();   // kural ihlalinde DomainHatasi; silme hiç çağrılmaz
        await _yazici.SilAsync(siparis, ct);
        return true;
    }
}
