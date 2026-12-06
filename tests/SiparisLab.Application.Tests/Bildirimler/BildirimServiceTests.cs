using SiparisLab.Application.Bildirimler;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Bildirimler;

namespace SiparisLab.Application.Tests.Bildirimler;

public class BildirimServiceTests
{
    [Fact]
    public async Task Yalnizca_giris_yapanin_bildirimleri_istenir()
    {
        var depo = new Mock<IBildirimRepository>();
        depo.Setup(d => d.ListeleAsync(Sahte.MusteriId, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Bildirim(Sahte.MusteriId, Guid.NewGuid(), "merhaba")]);

        var sonuc = await new BildirimService(depo.Object, Sahte.Musteri().Object).ListeleAsync();

        Assert.Equal("merhaba", Assert.Single(sonuc).Metin);
    }
}
