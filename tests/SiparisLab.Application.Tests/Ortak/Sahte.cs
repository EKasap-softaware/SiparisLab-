using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Ortak;

internal static class Sahte
{
    public const string MusteriId = "musteri-1";

    // yonetebilir: "bu sipariş senin mi?" sorusunun cevabı. Kuralın kendisi AktifKullanici testinde.
    public static Mock<IAktifKullanici> Musteri(bool yonetebilir = true)
        => Kullanici(MusteriId, admin: false, yonetebilir);

    public static Mock<IAktifKullanici> Admin() => Kullanici("admin-1", admin: true, yonetebilir: true);

    public static Mock<IAktifKullanici> GirisYapmamis()
    {
        var sahte = new Mock<IAktifKullanici>();
        sahte.Setup(k => k.GirisYapmisId()).Throws(new YetkiHatasi("Bu işlem için giriş yapmalısın."));
        return sahte;
    }

    public static Siparis Siparis(decimal tutar = 10m, string ad = "Ali Veli", string musteriId = MusteriId)
        => new(musteriId, ad, tutar);

    private static Mock<IAktifKullanici> Kullanici(string id, bool admin, bool yonetebilir)
    {
        var sahte = new Mock<IAktifKullanici>();
        sahte.Setup(k => k.Id).Returns(id);
        sahte.Setup(k => k.GirisYapmisId()).Returns(id);
        sahte.Setup(k => k.AdSoyad).Returns("Ali Veli");
        sahte.Setup(k => k.AdminMi).Returns(admin);
        sahte.Setup(k => k.Yonetebilir(It.IsAny<Siparis>())).Returns(yonetebilir);
        return sahte;
    }

    public static Mock<ISiparisRepository> Depo(Siparis siparis)
    {
        var depo = new Mock<ISiparisRepository>();
        depo.Setup(d => d.BulAsync(siparis.Id, It.IsAny<CancellationToken>())).ReturnsAsync(siparis);
        return depo;
    }
}
