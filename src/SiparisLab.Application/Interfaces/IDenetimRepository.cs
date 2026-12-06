using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Denetim;

namespace SiparisLab.Application.Interfaces;

public interface IDenetimRepository
{
    // En yeni kayıt üstte.
    Task<Sayfa<DenetimKaydi>> SayfaGetirAsync(SayfaIstegi istek, CancellationToken ct = default);
}
