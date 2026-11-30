// src/SiparisLab.Application/SiparisIptalServisi.cs
namespace SiparisLab.Application;

public class SiparisIptalServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly ISiparisYazici _yazici;

    public SiparisIptalServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici)
    {
        _okuyucu = okuyucu;
        _yazici = yazici;
    }

    public async Task<bool> IptalEtAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await _okuyucu.IdIleGetirAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.IptalEt();
        await _yazici.KaydetAsync(ct);
        return true;
    }
}
