using SiparisLab.Application.Denetim;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Denetim;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Tests.Denetim;

public class DenetimServiceTests
{
    private readonly Mock<IDenetimRepository> _depo = new();

    private DenetimService Servis(Mock<IAktifKullanici> kullanici) => new(_depo.Object, kullanici.Object);

    [Fact]
    public async Task Yonetici_kayitlari_gorur_ve_alanlar_eslenir()
    {
        var kayit = new DenetimKaydi("u1", "Ayşe", "Değişti", "Siparis", Guid.NewGuid(), "Durum: Yeni → Odendi");
        _depo.Setup(d => d.SayfaGetirAsync(It.IsAny<SayfaIstegi>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<DenetimKaydi>([kayit], 1, 20, 1));

        var sayfa = await Servis(Sahte.Admin()).SayfaGetirAsync(new SayfaIstegi());

        var dto = Assert.Single(sayfa.Ogeler);
        Assert.Equal("Ayşe", dto.KullaniciAdi);
        Assert.Equal("Durum: Yeni → Odendi", dto.Ozet);
        Assert.Equal(1, sayfa.ToplamKayit);
    }

    [Fact]
    public async Task Yonetici_olmayan_denetim_kaydini_goremez()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(Sahte.Musteri()).SayfaGetirAsync(new SayfaIstegi()));

        _depo.VerifyNoOtherCalls();
    }

    [Fact]
    public void Kayit_olusurken_uzun_ozet_kisaltilir()
    {
        var kayit = new DenetimKaydi(null, "Sistem", "Değişti", "Personel", Guid.NewGuid(), new string('x', 5000));

        Assert.Equal(DenetimKaydi.OzetEnFazla, kayit.Ozet.Length);
        Assert.Null(kayit.KullaniciId);
    }
}
