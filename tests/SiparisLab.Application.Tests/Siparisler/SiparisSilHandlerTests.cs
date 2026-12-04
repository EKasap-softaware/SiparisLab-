using SiparisLab.Application.Siparisler.Komutlar.SiparisSil;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisSilHandlerTests
{
    private readonly Mock<IUnitOfWork> _kayit = new();
    private readonly Siparis _siparis = Sahte.Siparis();
    private readonly Mock<ISiparisRepository> _depo;

    public SiparisSilHandlerTests() => _depo = Sahte.Depo(_siparis);

    private SiparisSilHandler Handler(Mock<IAktifKullanici>? kullanici = null)
        => new(_depo.Object, _kayit.Object, (kullanici ?? Sahte.Admin()).Object);

    [Fact]
    public async Task Musteri_silemez_ve_siparise_bakilmaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Handler(Sahte.Musteri()).IsleAsync(new SiparisSilKomutu(_siparis.Id)));

        _depo.VerifyNoOtherCalls();
        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Admin_sonuclanmis_siparisi_siler()
    {
        _siparis.IptalEt();

        Assert.True(await Handler().IsleAsync(new SiparisSilKomutu(_siparis.Id)));

        _depo.Verify(d => d.Sil(_siparis), Times.Once);
        _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Olmayan_siparis_false_doner()
    {
        Assert.False(await Handler().IsleAsync(new SiparisSilKomutu(Guid.NewGuid())));

        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Yeni_siparis_silinemez()
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Handler().IsleAsync(new SiparisSilKomutu(_siparis.Id)));

        _depo.Verify(d => d.Sil(It.IsAny<Siparis>()), Times.Never);
        _kayit.VerifyNoOtherCalls();
    }
}
