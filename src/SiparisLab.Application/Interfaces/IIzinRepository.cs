using SiparisLab.Domain.Izinler;

namespace SiparisLab.Application.Interfaces;

public interface IIzinRepository
{
    void Ekle(IzinTalebi izin);
    Task<IzinTalebi?> BulAsync(Guid id, CancellationToken ct = default);

    // Reddedilmemiş (bekleyen ya da onaylı) bir izin bu tarihlerle kesişiyor mu?
    Task<bool> CakisanVarMiAsync(Guid personelId, DateOnly baslangic, DateOnly bitis, CancellationToken ct = default);

    // kullaniciId null ise herkesin talepleri.
    Task<List<IzinTalebi>> ListeleAsync(string? kullaniciId, IzinDurumu? durum, CancellationToken ct = default);
}
