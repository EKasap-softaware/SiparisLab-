using SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisOlusturHandlerTests
{
    private readonly Mock<ISiparisRepository> _siparisler = new();
    private readonly Mock<IUnitOfWork> _kayit = new();

    private SiparisOlusturHandler Handler(Mock<IAktifKullanici>? kullanici = null)
        => new(_siparisler.Object, _kayit.Object, (kullanici ?? Sahte.Musteri()).Object, new SiparisOlusturValidator());

    [Fact]
    public async Task Siparis_giris_yapan_adina_eklenir_ve_bir_kez_kaydedilir()
    {
        Siparis? eklenen = null;
        _siparisler.Setup(s => s.Ekle(It.IsAny<Siparis>())).Callback((Siparis s) => eklenen = s);

        var sonuc = await Handler().IsleAsync(new SiparisOlusturKomutu(100m));

        Assert.Equal(sonuc.Id, eklenen!.Id);
        Assert.Equal(Sahte.MusteriId, eklenen.MusteriId);
        Assert.Equal("Ali Veli", sonuc.MusteriAdi);
        Assert.IsType<SiparisOlusturuldu>(Assert.Single(eklenen.Olaylar));
        _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Gecersiz_tutar_kaydedilmez(int tutar)
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Handler().IsleAsync(new SiparisOlusturKomutu(tutar)));

        _siparisler.VerifyNoOtherCalls();
        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_siparis_olusturamaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(
            () => Handler(Sahte.GirisYapmamis()).IsleAsync(new SiparisOlusturKomutu(100m)));

        _kayit.VerifyNoOtherCalls();
    }
}
