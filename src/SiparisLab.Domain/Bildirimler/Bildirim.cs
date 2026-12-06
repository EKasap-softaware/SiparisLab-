using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Bildirimler;

public class Bildirim : BaseEntity
{
    // EF Core veritabanından okurken kullanır.
    private Bildirim()
    {
    }

    // Sipariş bildirimi.
    public Bildirim(string aliciId, Guid siparisId, string metin) : this(aliciId, metin)
    {
        if (siparisId == Guid.Empty)
            throw new DomainHatasi("Bildirimin bir siparişi olmalı.");
        SiparisId = siparisId;
    }

    private Bildirim(string aliciId, string metin)
    {
        if (string.IsNullOrWhiteSpace(aliciId))
            throw new DomainHatasi("Bildirimin bir alıcısı olmalı.");
        if (string.IsNullOrWhiteSpace(metin))
            throw new DomainHatasi("Bildirimin bir metni olmalı.");

        Id = Guid.NewGuid();
        AliciId = aliciId;
        Metin = metin;
        OlusturmaTarihi = DateTime.UtcNow;
    }

    // İzin sonucu bildirimi: konu sipariş değil izin talebi.
    public static Bildirim IzinIcin(string kullaniciId, Guid izinTalebiId, string metin)
    {
        if (izinTalebiId == Guid.Empty)
            throw new DomainHatasi("Bildirimin bir izin talebi olmalı.");
        return new Bildirim(kullaniciId, metin) { IzinTalebiId = izinTalebiId };
    }

    public string AliciId { get; private set; } = null!;     // bildirimi alan kullanıcı (müşteri ya da personel)
    public Guid? SiparisId { get; private set; }             // SiparisId ve IzinTalebiId'den yalnızca biri doludur
    public Guid? IzinTalebiId { get; private set; }
    public string Metin { get; private set; } = null!;
    public DateTime OlusturmaTarihi { get; private set; }
}
