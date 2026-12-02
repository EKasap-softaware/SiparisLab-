using SiparisLab.Domain;

namespace SiparisLab.Application.Arayuzler;

public interface ISiparisOkuyucu
{
    Task<Siparis?> IdIleGetirAsync(Guid id, CancellationToken ct = default);

    // musteriId null ise herkesin siparişleri (admin), doluysa yalnızca o müşterinin.
    // Filtre veritabanında (WHERE) uygulanır; tüm tabloyu çekip bellekte süzmekten çok daha ucuz.
    Task<List<Siparis>> ListeleAsync(SiparisDurumu? durum = null, string? musteriId = null, CancellationToken ct = default);
}
