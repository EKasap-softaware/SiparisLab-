using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisServiceTests
{
    private readonly Siparis _siparis = Sahte.Siparis(tutar: 42m);
    private readonly Mock<ISiparisRepository> _depo;
    private readonly Mock<IUnitOfWork> _kayit = new();

    public SiparisServiceTests() => _depo = Sahte.Depo(_siparis);

    private SiparisService Servis(Mock<IAktifKullanici>? kullanici = null)
        => new(_depo.Object, _kayit.Object, (kullanici ?? Sahte.Musteri()).Object);

    private void KayitSayisi(Times kac) => _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), kac);

    // ---- oluşturma

    [Fact]
    public async Task Siparis_giris_yapan_adina_eklenir_ve_bir_kez_kaydedilir()
    {
        Siparis? eklenen = null;
        _depo.Setup(s => s.Ekle(It.IsAny<Siparis>())).Callback((Siparis s) => eklenen = s);

        var sonuc = await Servis().OlusturAsync(new SiparisOlusturIstegi(100m));

        Assert.Equal(sonuc.Id, eklenen!.Id);
        Assert.Equal(Sahte.MusteriId, eklenen.MusteriId);
        Assert.Equal("Ali Veli", sonuc.MusteriAdi);
        Assert.IsType<SiparisOlusturuldu>(Assert.Single(eklenen.Olaylar));
        KayitSayisi(Times.Once());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public async Task Gecersiz_tutar_kaydedilmez(int tutar)
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Servis().OlusturAsync(new SiparisOlusturIstegi(tutar)));

        _depo.VerifyNoOtherCalls();
        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_siparis_olusturamaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(
            () => Servis(Sahte.GirisYapmamis()).OlusturAsync(new SiparisOlusturIstegi(100m)));

        _kayit.VerifyNoOtherCalls();
    }

    // ---- okuma

    [Fact]
    public async Task Siparis_dto_olarak_doner()
    {
        var sonuc = await Servis().GetirAsync(_siparis.Id);

        Assert.Equal(_siparis.Id, sonuc!.Id);
        Assert.Equal(42m, sonuc.Tutar);
    }

    [Fact]
    public async Task Baskasinin_siparisi_yok_gibi_doner()
        => Assert.Null(await Servis(Sahte.BaskaMusteri()).GetirAsync(_siparis.Id));

    [Fact]
    public async Task Admin_baskasinin_siparisini_gorur()
        => Assert.NotNull(await Servis(Sahte.Admin()).GetirAsync(_siparis.Id));

    [Fact]
    public async Task Musteri_icin_yalnizca_kendi_siparisleri_istenir()
    {
        _depo.Setup(d => d.ListeleAsync(Sahte.MusteriId, SiparisDurumu.Yeni, It.IsAny<CancellationToken>()))
            .ReturnsAsync([_siparis]);

        var sonuc = await Servis().ListeleAsync(SiparisDurumu.Yeni);

        Assert.Equal(42m, Assert.Single(sonuc).Tutar);
    }

    [Fact]
    public async Task Admin_icin_butun_siparisler_istenir()
    {
        _depo.Setup(d => d.ListeleAsync(null, null, It.IsAny<CancellationToken>())).ReturnsAsync([_siparis]);

        Assert.Single(await Servis(Sahte.Admin()).ListeleAsync());
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_listeleyemez()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(Sahte.GirisYapmamis()).ListeleAsync());

        _depo.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Sayfa_bilgisi_korunur_ve_ogeler_dto_olur()
    {
        var istek = new SayfaIstegi(3, 2);
        _depo.Setup(d => d.SayfaGetirAsync(Sahte.MusteriId, null, istek, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Sayfa<Siparis>([_siparis], 3, 2, 5));

        var sayfa = await Servis().SayfaGetirAsync(null, istek);

        Assert.Equal(5, sayfa.ToplamKayit);
        Assert.Equal(3, sayfa.ToplamSayfa);
        Assert.Equal(42m, Assert.Single(sayfa.Ogeler).Tutar);
    }

    // ---- ödeme ve iptal

    private Task<bool> Degistir(bool ode, Guid id, Mock<IAktifKullanici>? kullanici = null)
        => ode ? Servis(kullanici).OdeAsync(id) : Servis(kullanici).IptalEtAsync(id);

    [Theory]
    [InlineData(true, SiparisDurumu.Odendi)]
    [InlineData(false, SiparisDurumu.Iptal)]
    public async Task Durum_degisir_ve_kaydedilir(bool ode, SiparisDurumu beklenen)
    {
        Assert.True(await Degistir(ode, _siparis.Id));

        Assert.Equal(beklenen, _siparis.Durum);
        KayitSayisi(Times.Once());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Olmayan_ya_da_baskasinin_siparisi_degismez(bool ode)
    {
        Assert.False(await Degistir(ode, Guid.NewGuid()));
        Assert.False(await Degistir(ode, _siparis.Id, Sahte.BaskaMusteri()));

        Assert.Equal(SiparisDurumu.Yeni, _siparis.Durum);
        _kayit.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Sonuclanmis_siparis_icin_hata_verir_ve_kaydetmez(bool ode)
    {
        _siparis.Ode();

        await Assert.ThrowsAsync<DomainHatasi>(() => Degistir(ode, _siparis.Id));

        _kayit.VerifyNoOtherCalls();
    }

    // ---- silme

    [Fact]
    public async Task Musteri_silemez_ve_siparise_bakilmaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis().SilAsync(_siparis.Id));

        _depo.VerifyNoOtherCalls();
        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Admin_sonuclanmis_siparisi_siler()
    {
        _siparis.IptalEt();

        Assert.True(await Servis(Sahte.Admin()).SilAsync(_siparis.Id));

        _depo.Verify(d => d.Sil(_siparis), Times.Once);
        KayitSayisi(Times.Once());
    }

    [Fact]
    public async Task Olmayan_siparis_silinmez()
    {
        Assert.False(await Servis(Sahte.Admin()).SilAsync(Guid.NewGuid()));

        _kayit.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Yeni_siparis_silinemez()
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Servis(Sahte.Admin()).SilAsync(_siparis.Id));

        _depo.Verify(d => d.Sil(It.IsAny<Siparis>()), Times.Never);
        _kayit.VerifyNoOtherCalls();
    }
}
