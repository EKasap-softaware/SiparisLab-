using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Personeller;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Application.Tests.Personeller;

public class PersonelServiceTests
{
    private static readonly Guid DepartmanId = Guid.NewGuid();

    private readonly Mock<IPersonelRepository> _personeller = new();
    private readonly Mock<IDepartmanRepository> _departmanlar = new();
    private readonly Mock<IKullaniciHesaplari> _hesaplar = new();
    private readonly Mock<IUnitOfWork> _kayit = new();

    public PersonelServiceTests()
    {
        _departmanlar.Setup(d => d.VarMiAsync(DepartmanId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _hesaplar.Setup(h => h.PersonelHesabiAcAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync("yeni-kullanici");
    }

    private static PersonelOlusturIstegi Komut(string unvan = "Uzman", Guid? departman = null)
        => new("Ayşe Yılmaz", "ayse@ornek.test", "sifre", departman ?? DepartmanId, unvan, new DateOnly(2026, 1, 5));

    private Task<Guid> Olustur(PersonelOlusturIstegi komut, Mock<IAktifKullanici>? kullanici = null)
        => new PersonelService(_personeller.Object, _departmanlar.Object, _hesaplar.Object, _kayit.Object,
            (kullanici ?? Sahte.Admin()).Object).OlusturAsync(komut);

    private void HesapAcmaSayisi(Times kac)
        => _hesaplar.Verify(h => h.PersonelHesabiAcAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), kac);

    [Fact]
    public async Task Hesap_ve_personel_kaydi_acilir()
    {
        await Olustur(Komut());

        _personeller.Verify(p => p.Ekle(It.Is<Personel>(x => x.KullaniciId == "yeni-kullanici")), Times.Once);
        _hesaplar.Verify(h => h.SilAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Yonetici_olmayan_personel_ekleyemez()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Olustur(Komut(), Sahte.Musteri()));

        HesapAcmaSayisi(Times.Never());
    }

    [Fact]
    public async Task Gecersiz_girdide_hesap_hic_acilmaz()
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Olustur(Komut(unvan: "")));
        await Assert.ThrowsAsync<DomainHatasi>(() => Olustur(Komut(departman: Guid.NewGuid())));

        HesapAcmaSayisi(Times.Never());
    }

    [Fact]
    public async Task Personel_yazilamazsa_acilan_hesap_silinir()
    {
        _kayit.Setup(k => k.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("db"));

        await Assert.ThrowsAsync<InvalidOperationException>(() => Olustur(Komut()));

        _hesaplar.Verify(h => h.SilAsync("yeni-kullanici"), Times.Once);
    }
}
