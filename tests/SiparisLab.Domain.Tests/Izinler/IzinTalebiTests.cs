using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Domain.Tests.Izinler;

public class IzinTalebiTests
{
    private static readonly DateOnly Bir = new(2026, 7, 1);

    private static IzinTalebi Izin(int gun = 3)
    {
        var personel = new Personel("k1", "Ayşe", Guid.NewGuid(), "Uzman", new DateOnly(2025, 1, 1));
        return new IzinTalebi(personel, Bir, Bir.AddDays(gun - 1), "tatil");
    }

    [Fact]
    public void Yeni_talep_bekler_ve_olay_uretmez()
    {
        var izin = Izin();

        Assert.Equal(IzinDurumu.Bekliyor, izin.Durum);
        Assert.Equal(3, izin.GunSayisi);
        Assert.Equal("k1", izin.KullaniciId);
        Assert.Empty(izin.Olaylar);
    }

    [Fact]
    public void Tek_gunluk_izin_olur() => Assert.Equal(1, Izin(1).GunSayisi);

    [Fact]
    public void Bitis_baslangictan_once_olamaz() => Assert.Throws<DomainHatasi>(() => Izin(0));

    [Theory]
    [InlineData(true, IzinDurumu.Onaylandi)]
    [InlineData(false, IzinDurumu.Reddedildi)]
    public void Sonuclanan_talep_olay_uretir(bool onay, IzinDurumu beklenen)
    {
        var izin = Izin();

        if (onay) izin.Onayla(); else izin.Reddet();

        Assert.Equal(beklenen, izin.Durum);
        var olay = Assert.IsType<IzinSonuclandi>(Assert.Single(izin.Olaylar));
        Assert.Equal(onay, olay.Onaylandi);
        Assert.Equal(izin.Id, olay.IzinId);
    }

    [Fact]
    public void Sonuclanmis_talep_ikinci_kez_degistirilemez()
    {
        var izin = Izin();
        izin.Onayla();

        Assert.Throws<DomainHatasi>(izin.Reddet);
        Assert.Throws<DomainHatasi>(izin.Onayla);
    }
}
