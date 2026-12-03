using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Application;

public class SiparisServisiTests
{
    private readonly Mock<ISiparisYazici> _yazici = new();
    private readonly Mock<IOlayKutusu> _kutu = new();

    // Varsayılan: "Ali Veli" adlı müşteri giriş yapmış
    private SiparisServisi Servis(IAktifKullanici? kullanici = null)
        => new(_yazici.Object, _kutu.Object, kullanici ?? SahteKullanici.Musteri());

    // Sıra önemli: olay önce kutuya konur, sonra tek kayıt işlemi ikisini birlikte yazar.
    [Fact]
    public async Task Olay_kutuya_siparis_kaydedilmeden_once_konur()
    {
        var adimlar = new List<string>();
        _kutu.Setup(k => k.Ekle(It.IsAny<SiparisOlusturuldu>())).Callback(() => adimlar.Add("kutu"));
        _yazici
            .Setup(y => y.EkleAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()))
            .Callback(() => adimlar.Add("kayit"))
            .Returns(Task.CompletedTask);

        var siparis = await Servis().SiparisOlusturAsync(100m);

        Assert.Equal(["kutu", "kayit"], adimlar);
        _kutu.Verify(k => k.Ekle(It.Is<SiparisOlusturuldu>(o => o.SiparisId == siparis.Id && o.Tutar == 100m)), Times.Once);
        _yazici.Verify(y => y.EkleAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Siparis_giris_yapan_musteri_adina_olusturulur()
    {
        var siparis = await Servis(SahteKullanici.Musteri("musteri-9", "Ayşe Kaya")).SiparisOlusturAsync(100m);

        Assert.Equal("musteri-9", siparis.MusteriId);
        Assert.Equal("Ayşe Kaya", siparis.MusteriAdi);   // ad formdan değil hesaptan gelir
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_siparis_olusturamaz()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(SahteKullanici.GirisYapmamis()).SiparisOlusturAsync(100m));

        _yazici.VerifyNoOtherCalls();
        _kutu.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Gecersiz_tutarda_hic_bir_sey_cagrilmaz()
    {
        await Assert.ThrowsAsync<DomainHatasi>(() => Servis().SiparisOlusturAsync(-5m));

        _yazici.VerifyNoOtherCalls();
        _kutu.VerifyNoOtherCalls();
    }
}
