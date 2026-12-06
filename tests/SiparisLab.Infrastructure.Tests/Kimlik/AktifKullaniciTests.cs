using SiparisLab.Domain.Ortak;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Infrastructure.Tests.Kimlik;

public class AktifKullaniciTests
{
    [Fact]
    public void Musterinin_kimligi_ve_adi_okunur_yonetici_degildir()
    {
        var musteri = SahteKullanici.Musteri();

        Assert.Equal(SahteKullanici.MusteriId, musteri.GirisYapmisId());
        Assert.Equal("Ali Veli", musteri.AdSoyad);
        Assert.False(musteri.AdminMi);
    }

    [Fact]
    public void Admin_rolu_taninir() => Assert.True(SahteKullanici.Admin().AdminMi);

    [Fact]
    public void Giris_yapmamis_kullanicinin_kimligi_yoktur()
    {
        var kimse = SahteKullanici.GirisYapmamis();

        Assert.Throws<YetkiHatasi>(() => kimse.GirisYapmisId());
        Assert.False(kimse.AdminMi);
    }
}
