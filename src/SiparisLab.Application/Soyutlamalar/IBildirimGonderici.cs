using SiparisLab.Domain.Bildirimler;

namespace SiparisLab.Application.Soyutlamalar;

// Bildirimi kullanıcıya ulaştırır. Şu an tek uygulaması site içi bildirim (veritabanı).
public interface IBildirimGonderici
{
    Task GonderAsync(Bildirim bildirim, CancellationToken ct = default);
}
