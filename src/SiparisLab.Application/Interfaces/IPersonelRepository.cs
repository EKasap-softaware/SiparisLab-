using SiparisLab.Domain.Personeller;

namespace SiparisLab.Application.Interfaces;

public interface IPersonelRepository
{
    void Ekle(Personel personel);
    Task<Personel?> KullaniciyaGoreBulAsync(string kullaniciId, CancellationToken ct = default);
    Task<List<Personel>> ListeleAsync(CancellationToken ct = default);
}
