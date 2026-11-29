// src/SiparisLab.Application/SiparisSorguServisi.cs
using SiparisLab.Domain;

namespace SiparisLab.Application;

public class SiparisSorguServisi
{
    private readonly ISiparisOkuyucu _okuyucu;

    public SiparisSorguServisi(ISiparisOkuyucu okuyucu)
    {
        _okuyucu = okuyucu;
    }

    public Task<Siparis?> GetirAsync(Guid id, CancellationToken ct = default)
        => _okuyucu.IdIleGetirAsync(id, ct);

    public Task<List<Siparis>> ListeleAsync(SiparisDurumu? durum = null, CancellationToken ct = default)
        => _okuyucu.ListeleAsync(durum, ct);
}