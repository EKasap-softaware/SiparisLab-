using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Application;

public class SiparisliSohbetServisiTests
{
    private readonly Mock<ISiparisOkuyucu> _okuyucu = new();
    private readonly Mock<ISohbetAsistani> _asistan = new();
    private string _bilgi = "";

    private SiparisliSohbetServisi Servis(IAktifKullanici? kullanici = null)
    {
        var aktif = kullanici ?? SahteKullanici.Musteri();
        _asistan
            .Setup(a => a.SorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, string? bilgi, CancellationToken _) => _bilgi = bilgi ?? "")
            .ReturnsAsync("cevap");
        return new SiparisliSohbetServisi(new SiparisSorguServisi(_okuyucu.Object, aktif), aktif, _asistan.Object);
    }

    private void OkuyucuDondurur(params Siparis[] siparisler)
        => _okuyucu
            .Setup(o => o.ListeleAsync(It.IsAny<SiparisDurumu?>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(siparisler.ToList());

    private static Siparis Yeni(decimal tutar, string ad = "Ali Veli") => new(SahteKullanici.MusteriId, ad, tutar);

    [Fact]
    public async Task Musterinin_yalnizca_kendi_siparisleri_bota_verilir()
    {
        var siparis = Yeni(149.90m);
        OkuyucuDondurur(siparis);

        var cevap = await Servis().SorAsync("siparisim var mi?");

        Assert.Equal("cevap", cevap);
        _okuyucu.Verify(o => o.ListeleAsync(null, SahteKullanici.MusteriId, It.IsAny<CancellationToken>()), Times.Once);
        Assert.Contains(siparis.Id.ToString()[..8], _bilgi);
        Assert.Contains("149,90 TL", _bilgi);
    }

    [Fact]
    public async Task Oturum_kimligi_giris_yapan_kullanicidir()
    {
        OkuyucuDondurur();

        await Servis().SorAsync("merhaba");

        _asistan.Verify(a => a.SorAsync("merhaba", SahteKullanici.MusteriId, It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Sayilar_ve_toplamlar_hazir_hesaplanir()
    {
        var odenen = Yeni(30m);
        odenen.Ode();
        OkuyucuDondurur(Yeni(10m), Yeni(20m), odenen);

        await Servis().SorAsync("kac siparisim var?");

        Assert.Contains("Toplam siparis sayisi: 3", _bilgi);
        Assert.Contains("Yeni (odeme bekliyor): 2 adet, hepsinin toplami 30,00 TL", _bilgi);
        Assert.Contains("Odendi: 1 adet, hepsinin toplami 30,00 TL", _bilgi);
        Assert.Contains("Iptal: 0 adet, hepsinin toplami 0,00 TL", _bilgi);
    }

    [Fact]
    public async Task En_fazla_20_siparis_listelenir_ama_toplam_hepsini_sayar()
    {
        OkuyucuDondurur(Enumerable.Range(1, 25).Select(i => Yeni(i)).ToArray());

        await Servis().SorAsync("listele");

        Assert.Contains("Toplam siparis sayisi: 25", _bilgi);
        Assert.Equal(20, _bilgi.Split('\n').Count(satir => satir.StartsWith("- ")));
    }

    [Fact]
    public async Task Musteri_listesinde_musteri_adi_gonderilmez()
    {
        OkuyucuDondurur(Yeni(10m, "Gizli Ad"));

        await Servis().SorAsync("listele");

        Assert.DoesNotContain("Gizli Ad", _bilgi);
    }

    [Fact]
    public async Task Yonetici_hangi_siparisin_kime_ait_oldugunu_gorur()
    {
        OkuyucuDondurur(Yeni(10m, "Ayse Kaya"));

        await Servis(SahteKullanici.Admin()).SorAsync("listele");

        Assert.Contains("Ayse Kaya", _bilgi);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_soru_soramaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(SahteKullanici.GirisYapmamis()).SorAsync("merhaba"));

        _asistan.VerifyNoOtherCalls();
    }
}
