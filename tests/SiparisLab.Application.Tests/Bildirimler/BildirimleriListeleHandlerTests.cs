using SiparisLab.Application.Bildirimler.Sorgular.BildirimleriListele;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Bildirimler;

namespace SiparisLab.Application.Tests.Bildirimler;

public class BildirimleriListeleHandlerTests
{
    [Fact]
    public async Task Yalnizca_giris_yapanin_bildirimleri_istenir()
    {
        var depo = new Mock<IBildirimRepository>();
        depo.Setup(d => d.ListeleAsync(Sahte.MusteriId, 50, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Bildirim(Sahte.MusteriId, Guid.NewGuid(), "merhaba")]);

        var sonuc = await new BildirimleriListeleHandler(depo.Object, Sahte.Musteri().Object)
            .IsleAsync(new BildirimleriListeleSorgusu());

        Assert.Equal("merhaba", Assert.Single(sonuc).Metin);
    }
}
