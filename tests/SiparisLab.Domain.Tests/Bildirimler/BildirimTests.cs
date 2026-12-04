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
}
