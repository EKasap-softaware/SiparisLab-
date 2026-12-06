using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Ortak;

internal static class Sahte
{
    public const string MusteriId = "musteri-1";

    public static Mock<IAktifKullanici> Musteri() => Kullanici(MusteriId, admin: false);

    // Sahte.Siparis'in sahibi olmayan bir müşteri.
    public static Mock<IAktifKullanici> BaskaMusteri() => Kullanici("musteri-2", admin: false);

    public static Mock<IAktifKullanici> Admin() => Kullanici("admin-1", admin: true);

    public static Mock<IAktifKullanici> GirisYapmamis()
    {
        var sahte = new Mock<IAktifKullanici>();
        sahte.Setup(k => k.GirisYapmisId()).Throws(new YetkiHatasi("Bu işlem için giriş yapmalısın."));
        return sahte;
    }

    public static Siparis Siparis(decimal tutar = 10m, string ad = "Ali Veli", string musteriId = MusteriId)
        => new(musteriId, ad, tutar);

    private static Mock<IAktifKullanici> Kullanici(string id, bool admin)
    {
        var sahte = new Mock<IAktifKullanici>();
        sahte.Setup(k => k.Id).Returns(id);
        sahte.Setup(k => k.GirisYapmisId()).Returns(id);
        sahte.Setup(k => k.AdSoyad).Returns("Ali Veli");
        sahte.Setup(k => k.AdminMi).Returns(admin);
        return sahte;
    }

    public static Mock<ISiparisRepository> Depo(Siparis siparis)
    {
        var depo = new Mock<ISiparisRepository>();
        depo.Setup(d => d.BulAsync(siparis.Id, It.IsAny<CancellationToken>())).ReturnsAsync(siparis);
        return depo;
    }
}
