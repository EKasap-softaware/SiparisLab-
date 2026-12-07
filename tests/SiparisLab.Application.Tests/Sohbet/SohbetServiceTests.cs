using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler;
using SiparisLab.Application.Sohbet;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Sohbet;

public class SohbetServiceTests
{
    private readonly Mock<ISohbetAsistani> _asistan = new();
    private readonly Mock<ISohbetHafizasi> _hafiza = new();
    private readonly Mock<ISiparisRepository> _depo = new();
    private readonly List<Siparis> _siparisler = [];
    private string _bilgi = "";
    private string _modelCevabi = "cevap";

    public SohbetServiceTests()
        => _depo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), It.IsAny<SiparisDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_siparisler);

    private Siparis SiparisEkle(decimal tutar = 10m, string ad = "Ali Veli", Action<Siparis>? hazirla = null)
    {
        var siparis = Sahte.Siparis(tutar, ad);
        hazirla?.Invoke(siparis);
        _siparisler.Add(siparis);
        return siparis;
    }

    private SohbetService Servis(Mock<IAktifKullanici>? kullanici = null, params string[] notlar)
    {
        var aktif = (kullanici ?? Sahte.Musteri()).Object;
        _hafiza.Setup(h => h.NotlariGetirAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(notlar.Select((n, i) => new HafizaNotu(i.ToString(), n)).ToList());
        _asistan
            .Setup(a => a.SorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, string? bilgi, CancellationToken _) => _bilgi = bilgi ?? "")
            .ReturnsAsync(() => _modelCevabi);
        return new SohbetService(new SiparisService(_depo.Object, Mock.Of<IUnitOfWork>(), aktif), aktif, _asistan.Object, _hafiza.Object);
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

    [Fact]
    public async Task Model_isaret_koyarsa_not_kaydedilir_ve_cevaptan_cikarilir()
    {
        _hafiza.Setup(h => h.NotEkleAsync(Sahte.MusteriId, "kapıya bırakılsın", It.IsAny<CancellationToken>())).ReturnsAsync(NotEklemeSonucu.Eklendi);
        _modelCevabi = "Tamam, not ettim.\n[[HAFIZA: kapıya bırakılsın]]";

        var cevap = await Servis().SorAsync("kargoyu hep kapıya bırakın");

        Assert.DoesNotContain("[[", cevap);
        Assert.Contains("Tamam, not ettim.", cevap);
        Assert.Contains("Hafızama ekledim: kapıya bırakılsın", cevap);
        _hafiza.Verify(h => h.NotEkleAsync(Sahte.MusteriId, "kapıya bırakılsın", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Ayni_not_zaten_varsa_kullaniciya_tekrar_eklendi_denmez()
    {
        _hafiza.Setup(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(NotEklemeSonucu.ZatenVar);
        _modelCevabi = "Tamam.\n[[HAFIZA: kapıya bırakılsın]]";

        var cevap = await Servis().SorAsync("kapıya bırakın");

        Assert.Equal("Tamam.", cevap);
    }

    [Fact]
    public async Task Hafiza_dolunca_en_eski_notun_silindigi_kullaniciya_soylenir()
    {
        _hafiza.Setup(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(NotEklemeSonucu.EklendiEskiSilindi);
        _modelCevabi = "Tamam.\n[[HAFIZA: kapıya bırakılsın]]";

        var cevap = await Servis().SorAsync("kapıya bırakın");

        Assert.Contains("en eski notu sildim", cevap);
    }

    [Fact]
    public async Task Isaret_yoksa_hafizaya_yazilmaz_ve_cevap_aynen_doner()
    {
        var cevap = await Servis().SorAsync("kac siparisim var?");

        Assert.Equal("cevap", cevap);
        _hafiza.Verify(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Cok_uzun_not_kaydedilmez()
    {
        _modelCevabi = $"Tamam.\n[[HAFIZA: {new string('a', 201)}]]";

        var cevap = await Servis().SorAsync("merhaba");

        Assert.Equal("Tamam.", cevap);
        _hafiza.Verify(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Hafiza_kapaliysa_cevap_yine_de_doner()
    {
        _hafiza.Setup(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new HafizaErisimHatasi(new Exception("mongo kapali")));
        _modelCevabi = "Tamam.\n[[HAFIZA: kapıya bırakılsın]]";

        var cevap = await Servis().SorAsync("kapıya bırakın");

        Assert.Equal("Tamam.", cevap);
    }

    [Fact]
    public async Task Model_talimati_bilgiyle_birlikte_gider()
    {
        await Servis().SorAsync("merhaba");

        Assert.Contains("[[HAFIZA:", _bilgi);
    }

    [Fact]
    public async Task Notlar_giris_yapan_kullanicinin_kimligiyle_listelenir_ve_silinir()
    {
        _hafiza.Setup(h => h.NotSilAsync(Sahte.MusteriId, "7", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var servis = Servis(notlar: ["a", "b"]);

        var liste = await servis.NotlariListeleAsync();
        var silindi = await servis.NotSilAsync("7");
        await servis.HafizayiTemizleAsync();

        Assert.Equal(["a", "b"], liste.Select(n => n.Metin));
        Assert.True(silindi);
        _hafiza.Verify(h => h.HepsiniSilAsync(Sahte.MusteriId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_hafizaya_dokunamaz()
    {
        var servis = Servis(Sahte.GirisYapmamis());

        await Assert.ThrowsAsync<YetkiHatasi>(() => servis.NotlariListeleAsync());
        await Assert.ThrowsAsync<YetkiHatasi>(() => servis.NotSilAsync("1"));
        await Assert.ThrowsAsync<YetkiHatasi>(() => servis.HafizayiTemizleAsync());
    }

    [Fact]
    public async Task Notlar_siparis_ozetiyle_birlikte_modele_verilir()
    {
        await Servis(notlar: "kapıya bırakılsın").SorAsync("merhaba");

        Assert.Contains("Toplam siparis sayisi: 0", _bilgi);
        Assert.Contains("- kapıya bırakılsın", _bilgi);
    }
}
