// src/SiparisLab.Application/ISiparisOkuyucu.cs
using SiparisLab.Domain;

namespace SiparisLab.Application;

public interface ISiparisOkuyucu
{
    Task<Siparis?> IdIleGetirAsync(Guid id, CancellationToken ct = default);
    Task<List<Siparis>> ListeleAsync(SiparisDurumu? durum = null, CancellationToken ct = default);
}