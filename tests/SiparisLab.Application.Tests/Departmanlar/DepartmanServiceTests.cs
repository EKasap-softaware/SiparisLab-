using SiparisLab.Application.Departmanlar;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Tests.Departmanlar;

public class DepartmanServiceTests
{
    private readonly Mock<IDepartmanRepository> _depo = new();
    private readonly Mock<IUnitOfWork> _kayit = new();

    private Task Olustur(Mock<IAktifKullanici> kullanici, string ad = "Muhasebe")
        => new DepartmanService(_depo.Object, _kayit.Object, kullanici.Object)
            .OlusturAsync(new DepartmanOlusturIstegi(ad));

    [Fact]
    public async Task Yonetici_departman_acar()
    {
        await Olustur(Sahte.Admin());

        _depo.Verify(d => d.Ekle(It.Is<Departman>(x => x.Ad == "Muhasebe")), Times.Once);
        _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Yonetici_olmayan_acamaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Olustur(Sahte.Musteri()));

        _depo.Verify(d => d.Ekle(It.IsAny<Departman>()), Times.Never);
    }

    [Fact]
    public async Task Ayni_adda_ikinci_departman_acilmaz()
    {
        _depo.Setup(d => d.AdVarMiAsync("Muhasebe", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DomainHatasi>(() => Olustur(Sahte.Admin()));

        _depo.Verify(d => d.Ekle(It.IsAny<Departman>()), Times.Never);
    }
}
