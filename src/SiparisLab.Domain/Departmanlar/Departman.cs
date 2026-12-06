using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Departmanlar;

public class Departman : BaseEntity
{
    public const int AdEnFazla = 100;

    private Departman()
    {
    }

    public Departman(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new DomainHatasi("Departman adı boş olamaz.");
        if (ad.Trim().Length > AdEnFazla)
            throw new DomainHatasi($"Departman adı en fazla {AdEnFazla} karakter olabilir.");

        Id = Guid.NewGuid();
        Ad = ad.Trim();
    }

    public string Ad { get; private set; } = null!;
}
