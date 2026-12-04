using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Soyutlamalar;

// Sipariş kayıtlarına erişim. musteriId null ise bütün müşterilerin siparişleri.
public interface ISiparisRepository
{
    void Ekle(Siparis siparis);
    void Sil(Siparis siparis);
    Task<Siparis?> BulAsync(Guid id, CancellationToken ct = default);
    Task<List<Siparis>> ListeleAsync(string? musteriId, SiparisDurumu? durum, CancellationToken ct = default);
    Task<Sayfa<Siparis>> SayfaGetirAsync(string? musteriId, SiparisDurumu? durum, SayfaIstegi istek, CancellationToken ct = default);
}
