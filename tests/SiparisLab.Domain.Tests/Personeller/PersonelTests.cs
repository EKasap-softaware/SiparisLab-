using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Domain.Tests.Personeller;

public class PersonelTests
{
    private static readonly DateOnly IseGiris = new(2026, 1, 5);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Departman_adi_bos_olamaz(string ad)
        => Assert.Throws<DomainHatasi>(() => new Departman(ad));

    [Fact]
    public void Departman_adinin_bosluklari_kirpilir()
        => Assert.Equal("Muhasebe", new Departman("  Muhasebe ").Ad);

    [Theory]
    [InlineData("", "Ayşe", "Uzman")]
    [InlineData("k1", " ", "Uzman")]
    [InlineData("k1", "Ayşe", "")]
    public void Personel_bos_degeri_reddeder(string kullaniciId, string adSoyad, string unvan)
        => Assert.Throws<DomainHatasi>(() => new Personel(kullaniciId, adSoyad, Guid.NewGuid(), unvan, IseGiris));

    [Fact]
    public void Personelin_departmani_olmali()
        => Assert.Throws<DomainHatasi>(() => new Personel("k1", "Ayşe", Guid.Empty, "Uzman", IseGiris));
}
