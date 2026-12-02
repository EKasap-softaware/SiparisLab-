using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Application;

public class SiparisSorguServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();

    private SiparisSorguServisi Servis(IAktifKullanici? kullanici = null)
        => new(_okuyucu.Object, kullanici ?? SahteKullanici.Musteri());

    private Siparis OkuyucuDondurur(string sahipId)
    {
        var siparis = new Siparis(sahipId, "Ali", 10m);
        _okuyucu
            .Setup(o => o.IdIleGetirAsync(siparis.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparis);
        return siparis;
    }

    [Fact]
    public async Task Getir_okuyucudan_gelen_siparisi_doner()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.MusteriId);
        var sonuc = await Servis().GetirAsync(siparis.Id);
        Assert.Same(siparis, sonuc);
    }

    [Fact]
    public async Task Musteri_baskasinin_siparisini_goremez()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.BaskaMusteriId);

        var sonuc = await Servis().GetirAsync(siparis.Id);

        Assert.Null(sonuc);   // "yok" gibi davranır: başkasının siparişinin var olduğu bile sızmaz
    }

    [Fact]
    public async Task Admin_her_siparisi_gorur()
    {
        var siparis = OkuyucuDondurur(SahteKullanici.BaskaMusteriId);

        var sonuc = await Servis(SahteKullanici.Admin()).GetirAsync(siparis.Id);

        Assert.Same(siparis, sonuc);
    }

    [Fact]
    public async Task Listele_durum_filtresini_okuyucuya_iletir()
    {
        _okuyucu
            .Setup(o => o.ListeleAsync(SiparisDurumu.Odendi, It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Siparis> { new(SahteKullanici.MusteriId, "Ali", 10m) });

        var sonuc = await Servis().ListeleAsync(SiparisDurumu.Odendi);

        Assert.Single(sonuc);
        _okuyucu.Verify(o => o.ListeleAsync(SiparisDurumu.Odendi, It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Musteri_yalnizca_kendi_siparislerini_listeler()
    {
        _okuyucu
            .Setup(o => o.ListeleAsync(It.IsAny<SiparisDurumu?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Siparis>());

        await Servis().ListeleAsync();

        _okuyucu.Verify(o => o.ListeleAsync(null, SahteKullanici.MusteriId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Admin_tum_siparisleri_listeler()
    {
        _okuyucu
            .Setup(o => o.ListeleAsync(It.IsAny<SiparisDurumu?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Siparis>());

        await Servis(SahteKullanici.Admin()).ListeleAsync();

        _okuyucu.Verify(o => o.ListeleAsync(null, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_listeleyemez()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(SahteKullanici.GirisYapmamis()).ListeleAsync());

        _okuyucu.VerifyNoOtherCalls();
    }
}
