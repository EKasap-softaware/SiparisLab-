using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Tests.Bildirimler;

public class BildirimTests
{
    [Theory]
    [InlineData("", "metin")]
    [InlineData("musteri", " ")]
    public void Bildirim_bos_degeri_reddeder(string musteriId, string metin)
        => Assert.Throws<DomainHatasi>(() => new Bildirim(musteriId, Guid.NewGuid(), metin));

    [Fact]
    public void Izin_bildiriminin_siparisi_yoktur()
    {
        var izinId = Guid.NewGuid();

        var bildirim = Bildirim.IzinIcin("k1", izinId, "metin");

        Assert.Null(bildirim.SiparisId);
        Assert.Equal(izinId, bildirim.IzinTalebiId);
    }
}
