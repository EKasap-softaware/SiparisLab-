using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Bildirimler;

public class Bildirim : TemelVarlik
{
    // EF Core veritabanından okurken kullanır.
    private Bildirim()
    {
    }

    public Bildirim(string musteriId, Guid siparisId, string metin)
    {
        if (string.IsNullOrWhiteSpace(musteriId))
            throw new DomainHatasi("Bildirimin bir müşterisi olmalı.");
        if (siparisId == Guid.Empty)
            throw new DomainHatasi("Bildirimin bir siparişi olmalı.");
        if (string.IsNullOrWhiteSpace(metin))
            throw new DomainHatasi("Bildirimin bir metni olmalı.");

        Id = Guid.NewGuid();
        MusteriId = musteriId;
        SiparisId = siparisId;
        Metin = metin;
        OlusturmaTarihi = DateTime.UtcNow;
    }

    public string MusteriId { get; private set; } = null!;
    public Guid SiparisId { get; private set; }
    public string Metin { get; private set; } = null!;
    public DateTime OlusturmaTarihi { get; private set; }
}
