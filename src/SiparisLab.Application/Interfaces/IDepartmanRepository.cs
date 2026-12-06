using SiparisLab.Domain.Departmanlar;

namespace SiparisLab.Application.Interfaces;

public interface IDepartmanRepository
{
    void Ekle(Departman departman);
    Task<bool> VarMiAsync(Guid id, CancellationToken ct = default);
    Task<bool> AdVarMiAsync(string ad, CancellationToken ct = default);
    Task<List<Departman>> ListeleAsync(CancellationToken ct = default);
}
