using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Siparisler;

public static class SiparisErisimi
{
    // Başkasının siparişi "yok" (null) döner: böylece siparişin var olduğu bile sızmaz.
    public static async Task<Siparis?> YonetilebilirBulAsync(
        this ISiparisRepository siparisler, Guid id, IAktifKullanici kullanici, CancellationToken ct = default)
    {
        var siparis = await siparisler.BulAsync(id, ct);
        return siparis is not null && kullanici.Yonetebilir(siparis) ? siparis : null;
    }
}
