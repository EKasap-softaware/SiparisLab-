using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Infrastructure.Tests.Kimlik;

// Sahiplik kuralı: yönetici her siparişi, müşteri yalnızca kendininkini yönetir.
public class AktifKullaniciTests
{
    private static readonly Siparis Baskasinin = new(SahteKullanici.BaskaMusteriId, "Ayşe", 10m);

    [Fact]
    public void Musteri_yalnizca_kendi_siparisini_yonetir()
    {
        var musteri = SahteKullanici.Musteri();

        Assert.True(musteri.Yonetebilir(new Siparis(SahteKullanici.MusteriId, "Ali", 10m)));
        Assert.False(musteri.Yonetebilir(Baskasinin));
    }

    [Fact]
    public void Admin_her_siparisi_yonetir()
        => Assert.True(SahteKullanici.Admin().Yonetebilir(Baskasinin));

    [Fact]
    public void Giris_yapmamis_kullanicinin_kimligi_yoktur()
    {
        var kimse = SahteKullanici.GirisYapmamis();

        Assert.Throws<YetkiHatasi>(() => kimse.GirisYapmisId());
        Assert.False(kimse.Yonetebilir(Baskasinin));
    }
}
