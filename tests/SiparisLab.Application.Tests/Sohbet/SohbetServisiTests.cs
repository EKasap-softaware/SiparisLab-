using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Sohbet;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Sohbet;

public class SohbetServisiTests
{
    private readonly Mock<ISohbetAsistani> _asistan = new();
    private readonly Mock<ISohbetHafizasi> _hafiza = new();
    private readonly Mock<ISiparisRepository> _depo = new();
    private readonly List<Siparis> _siparisler = [];
    private string _bilgi = "";

    public SohbetServisiTests()
        => _depo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), It.IsAny<SiparisDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_siparisler);

    private Siparis SiparisEkle(decimal tutar = 10m, string ad = "Ali Veli", Action<Siparis>? hazirla = null)
    {
        var siparis = Sahte.Siparis(tutar, ad);
        hazirla?.Invoke(siparis);
        _siparisler.Add(siparis);
        return siparis;
    }

    private SohbetServisi Servis(Mock<IAktifKullanici>? kullanici = null, params string[] notlar)
    {
        var aktif = (kullanici ?? Sahte.Musteri()).Object;
        _hafiza.Setup(h => h.NotlariGetirAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(notlar);
        _asistan
            .Setup(a => a.SorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, string? bilgi, CancellationToken _) => _bilgi = bilgi ?? "")
            .ReturnsAsync("cevap");
        return new SohbetServisi(new SiparisleriListeleHandler(_depo.Object, aktif), aktif, _asistan.Object, _hafiza.Object);
    }

    [Fact]
    public async Task Musteri_icin_kendi_siparisleri_istenir_ve_bota_verilir()
    {
        var benim = SiparisEkle(tutar: 149.90m);

        var cevap = await Servis().SorAsync("siparisim var mi?");

        Assert.Equal("cevap", cevap);
        Assert.Contains(benim.Id.ToString()[..8], _bilgi);
        Assert.Contains("149,90 TL", _bilgi);
        _depo.Verify(d => d.ListeleAsync(Sahte.MusteriId, null, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Oturum_kimligi_giris_yapan_kullanicidir()
    {
        await Servis().SorAsync("merhaba");

        _asistan.Verify(a => a.SorAsync("merhaba", Sahte.MusteriId, It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Sayilar_ve_toplamlar_hazir_hesaplanir()
    {
        SiparisEkle(tutar: 10m);
        SiparisEkle(tutar: 20m);
        SiparisEkle(tutar: 30m, hazirla: s => s.Ode());

        await Servis().SorAsync("kac siparisim var?");

        Assert.Contains("Toplam siparis sayisi: 3", _bilgi);
        Assert.Contains("Yeni (odeme bekliyor): 2 adet, hepsinin toplami 30,00 TL", _bilgi);
        Assert.Contains("Odendi: 1 adet, hepsinin toplami 30,00 TL", _bilgi);
        Assert.Contains("Iptal: 0 adet, hepsinin toplami 0,00 TL", _bilgi);
    }

    [Fact]
    public async Task En_fazla_20_siparis_listelenir_ama_toplam_hepsini_sayar()
    {
        for (var i = 1; i <= 25; i++)
            SiparisEkle(tutar: i);

        await Servis().SorAsync("listele");

        Assert.Contains("Toplam siparis sayisi: 25", _bilgi);
        Assert.Equal(20, _bilgi.Split('\n').Count(satir => satir.StartsWith("- ")));
    }

    [Fact]
    public async Task Musteri_adi_yalnizca_yoneticiye_gonderilir()
    {
        SiparisEkle(ad: "Gizli Ad");

        await Servis().SorAsync("listele");
        Assert.DoesNotContain("Gizli Ad", _bilgi);

        await Servis(Sahte.Admin()).SorAsync("listele");
        Assert.Contains("Gizli Ad", _bilgi);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_soru_soramaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(Sahte.GirisYapmamis()).SorAsync("merhaba"));

        _asistan.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("hatırla: kapıya bırakılsın")]
    [InlineData("HATIRLA: kapıya bırakılsın")]
    [InlineData("hatirla: kapıya bırakılsın")]
    public async Task Hatirla_komutu_notu_kaydeder_ve_modele_gitmez(string mesaj)
    {
        await Servis().SorAsync(mesaj);

        _hafiza.Verify(h => h.NotEkleAsync(Sahte.MusteriId, "kapıya bırakılsın", It.IsAny<CancellationToken>()), Times.Once);
        _asistan.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Bos_not_kaydedilmez()
    {
        await Servis().SorAsync("hatırla:   ");

        _hafiza.Verify(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData("unut")]
    [InlineData("UNUT")]
    public async Task Unut_komutu_hafizayi_siler(string mesaj)
    {
        await Servis().SorAsync(mesaj);

        _hafiza.Verify(h => h.HepsiniSilAsync(Sahte.MusteriId, It.IsAny<CancellationToken>()), Times.Once);
        _asistan.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Notlar_siparis_ozetiyle_birlikte_modele_verilir()
    {
        await Servis(notlar: "kapıya bırakılsın").SorAsync("merhaba");

        Assert.Contains("Toplam siparis sayisi: 0", _bilgi);
        Assert.Contains("- kapıya bırakılsın", _bilgi);
    }
}
