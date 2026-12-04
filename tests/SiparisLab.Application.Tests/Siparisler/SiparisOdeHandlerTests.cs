using SiparisLab.Application.Siparisler.Komutlar.SiparisOde;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisOdeHandlerTests
{
    private readonly Mock<IUnitOfWork> _kayit = new();
    private readonly Siparis _siparis = Sahte.Siparis();

    private SiparisOdeHandler Handler(bool yonetebilir = true)
        => new(Sahte.Depo(_siparis).Object, _kayit.Object, Sahte.Musteri(yonetebilir).Object);

    [Fact]
    public async Task Durum_degisir_ve_kaydedilir()
    {
        Assert.True(await Handler().IsleAsync(new SiparisOdeKomutu(_siparis.Id)));

        Assert.Equal(SiparisDurumu.Odendi, _siparis.Durum);
        _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Olmayan_siparis_false_doner()
    {
        Assert.False(await Handler().IsleAsync(new SiparisOdeKomutu(Guid.NewGuid())));

        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Baskasinin_siparisi_degismez()
    {
        Assert.False(await Handler(yonetebilir: false).IsleAsync(new SiparisOdeKomutu(_siparis.Id)));

        Assert.Equal(SiparisDurumu.Yeni, _siparis.Durum);
        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Sonuclanmis_siparis_icin_hata_verir_ve_kaydetmez()
    {
        _siparis.Ode();

        await Assert.ThrowsAsync<DomainHatasi>(() => Handler().IsleAsync(new SiparisOdeKomutu(_siparis.Id)));

        _kayit.VerifyNoOtherCalls();
    }
}
