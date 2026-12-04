using SiparisLab.Domain.Bildirimler;

namespace SiparisLab.Application.Soyutlamalar;

public interface IBildirimRepository
{
    Task<List<Bildirim>> ListeleAsync(string musteriId, int enFazla, CancellationToken ct = default);
}
