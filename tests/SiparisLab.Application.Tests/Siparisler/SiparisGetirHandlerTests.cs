using SiparisLab.Application.Siparisler.Sorgular.SiparisGetir;
using SiparisLab.Application.Tests.Ortak;

namespace SiparisLab.Application.Tests.Siparisler;

public class SiparisGetirHandlerTests
{
    [Fact]
    public async Task Siparis_dto_olarak_doner()
    {
        var siparis = Sahte.Siparis(tutar: 42m);
        var handler = new SiparisGetirHandler(Sahte.Depo(siparis).Object, Sahte.Musteri().Object);

        var sonuc = await handler.IsleAsync(new SiparisGetirSorgusu(siparis.Id));

        Assert.Equal(siparis.Id, sonuc!.Id);
        Assert.Equal(42m, sonuc.Tutar);
    }

    [Fact]
    public async Task Baskasinin_siparisi_yok_gibi_doner()
    {
        var siparis = Sahte.Siparis();
        var handler = new SiparisGetirHandler(Sahte.Depo(siparis).Object, Sahte.Musteri(yonetebilir: false).Object);

        Assert.Null(await handler.IsleAsync(new SiparisGetirSorgusu(siparis.Id)));
    }
}
