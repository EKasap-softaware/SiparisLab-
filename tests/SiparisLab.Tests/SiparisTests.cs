// tests/SiparisLab.Tests/SiparisTests.cs
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class SiparisTests
{
    [Fact]
    public void Gecerli_bilgilerle_yeni_siparis_olusur()
    {
        var siparis = new Siparis("Ali", 150m);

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
        Assert.Throws<DomainHatasi>(() => new Siparis("Ali", (decimal)tutar));
    }
    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void musteri_adi_bossa_hata_verir(string? musteriAdi)
    { Assert.Throws<DomainHatasi>(() => new Siparis(musteriAdi ?? "", 100m));
    }
    [Fact]
    public void Ode_durum_odendi_yapar()
    {
        var siparis = new Siparis("Ali", 150m);
        siparis.Ode();
        Assert.Equal(SiparisDurumu.Odendi,siparis.Durum);
    }
    [Fact]
    public void Iptal_edilen_siparis_odeyemez()
    {
        var siparis = new Siparis("Ali", 150m);
        siparis.Ode();
        Assert.Throws<DomainHatasi>(() => siparis.Ode());
    }
    [Fact]
    public void Odenmis_siparis_iptal_edilemez()
    {
        var siparis = new Siparis("Ali", 10m);
        siparis.Ode();

        Assert.Throws<DomainHatasi>(() => siparis.IptalEt());
    }
    [Fact]
    public void Yeni_siparis_silinemez()
    {
        var siparis = new Siparis("Ali", 50m);

        Assert.Throws<DomainHatasi>(() => siparis.SilinmeyiDogrula());
    }
    [Fact]
    public void Odenmis_siparis_silinebilir()
    {
        var siparis = new Siparis("Ali", 50m);
        siparis.Ode();

        var hata = Record.Exception(() => siparis.SilinmeyiDogrula());

        Assert.Null(hata);
    }
    [Fact]
    public void Iptal_edilmis_siparis_silinebilir()
    {
        var siparis = new Siparis("Ali", 50m);
        siparis.IptalEt();

        var hata = Record.Exception(() => siparis.SilinmeyiDogrula());

        Assert.Null(hata);
    }
}