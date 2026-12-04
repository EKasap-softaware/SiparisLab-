using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Domain.Tests.Siparisler;

public class SiparisTests
{
    private const string Musteri = "musteri-1";

    [Fact]
    public void Yeni_siparis_olusturuldu_olayi_uretir()
    {
        var siparis = new Siparis(Musteri, "Ali", 150m);

        var olay = Assert.IsType<SiparisOlusturuldu>(Assert.Single(siparis.Olaylar));
        Assert.Equal(siparis.Id, olay.SiparisId);
        Assert.Equal(Musteri, olay.MusteriId);
    }

    [Fact]
    public void Gecerli_bilgilerle_yeni_siparis_olusur()
    {
        var siparis = new Siparis(Musteri, "Ali", 150m);

        Assert.Equal("Ali", siparis.MusteriAdi);
        Assert.Equal(150m, siparis.Tutar);
        Assert.Equal(SiparisDurumu.Yeni, siparis.Durum);
        Assert.NotEqual(Guid.Empty, siparis.Id);
    }
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void Tutar_sifir_veya_negatifse_hata_verir(double tutar)
    {
        Assert.Throws<DomainHatasi>(() => new Siparis(Musteri, "Ali", (decimal)tutar));
    }
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void musteri_adi_bossa_hata_verir(string? musteriAdi)
    {
        Assert.Throws<DomainHatasi>(() => new Siparis(Musteri, musteriAdi ?? "", 100m));
    }
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void Musterisi_olmayan_siparis_olusturulamaz(string musteriId)
    {
        Assert.Throws<DomainHatasi>(() => new Siparis(musteriId, "Ali", 100m));
    }
    [Fact]
    public void Siparis_sahibini_tanir()
    {
        var siparis = new Siparis(Musteri, "Ali", 100m);

        Assert.Equal(Musteri, siparis.MusteriId);
        Assert.True(siparis.SahibiMi(Musteri));
        Assert.False(siparis.SahibiMi("musteri-2"));
        Assert.False(siparis.SahibiMi(null));
    }
    [Fact]
    public void Ode_durum_odendi_yapar()
    {
        var siparis = new Siparis(Musteri, "Ali", 150m);
        siparis.Ode();
        Assert.Equal(SiparisDurumu.Odendi, siparis.Durum);
    }
    [Fact]
    public void Iptal_edilen_siparis_odeyemez()
    {
        var siparis = new Siparis(Musteri, "Ali", 150m);
        siparis.Ode();
        Assert.Throws<DomainHatasi>(() => siparis.Ode());
    }
    [Fact]
    public void Odenmis_siparis_iptal_edilemez()
    {
        var siparis = new Siparis(Musteri, "Ali", 10m);
        siparis.Ode();

        Assert.Throws<DomainHatasi>(() => siparis.IptalEt());
    }
    [Fact]
    public void Yeni_siparis_silinemez()
    {
        var siparis = new Siparis(Musteri, "Ali", 50m);

        Assert.Throws<DomainHatasi>(() => siparis.SilinmeyiDogrula());
    }
    [Fact]
    public void Odenmis_siparis_silinebilir()
    {
        var siparis = new Siparis(Musteri, "Ali", 50m);
        siparis.Ode();

        var hata = Record.Exception(() => siparis.SilinmeyiDogrula());

        Assert.Null(hata);
    }
    [Fact]
    public void Iptal_edilmis_siparis_silinebilir()
    {
        var siparis = new Siparis(Musteri, "Ali", 50m);
        siparis.IptalEt();

        var hata = Record.Exception(() => siparis.SilinmeyiDogrula());

        Assert.Null(hata);
    }
}
