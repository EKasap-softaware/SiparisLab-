using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Izinler.Olaylar;

// Yönetici izin talebini onayladı ya da reddetti.
public record IzinSonuclandi(Guid IzinId, string KullaniciId, bool Onaylandi, DateOnly Baslangic, DateOnly Bitis)
    : IDomainOlayi;
