using SiparisLab.Application.Ortak;

namespace SiparisLab.Application.Tests.Ortak;

public class SayfalamaTests
{
    [Theory]
    [InlineData(0, 0, 1, 10)]
    [InlineData(-3, 500, 1, 100)]
    [InlineData(4, 25, 4, 25)]
    public void Sayfa_istegi_sinirlarin_disina_cikamaz(int no, int boyut, int beklenenNo, int beklenenBoyut)
    {
        var istek = new SayfaIstegi(no, boyut);

        Assert.Equal(beklenenNo, istek.No);
        Assert.Equal(beklenenBoyut, istek.Boyut);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10, 1)]
    [InlineData(11, 2)]
    public void Toplam_sayfa_kayit_sayisindan_hesaplanir(int toplamKayit, int beklenen)
        => Assert.Equal(beklenen, new Sayfa<int>([], 1, 10, toplamKayit).ToplamSayfa);
}
