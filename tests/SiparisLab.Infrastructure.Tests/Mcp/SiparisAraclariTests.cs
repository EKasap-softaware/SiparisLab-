using SiparisLab.Mcp.Araclar;
using SiparisLab.Mcp.Istemci;

namespace SiparisLab.Infrastructure.Tests.Mcp;

public class SiparisAraclariTests
{
    private readonly SahteApi _api = new();

    private SiparisAraclari Araclar()
        => new(new SiparisApiIstemcisi(
            new HttpClient(_api) { BaseAddress = new Uri("http://localhost:5213") },
            new McpAyarlari { Eposta = "ali@ornek.test", Sifre = "deneme" }));

    private static string Siparis(int tutar, string durum)
        => $$"""{"id":"{{Guid.NewGuid()}}","musteriAdi":"Ali Veli","tutar":{{tutar}},"durum":"{{durum}}","olusturmaTarihi":"2026-12-01T10:00:00Z"}""";

    [Fact]
    public async Task Ozet_adet_ve_toplamlari_duruma_gore_hesaplar()
    {
        _api.SiparislerJson = $"[{Siparis(10, "Yeni")},{Siparis(20, "Yeni")},{Siparis(5, "Odendi")}]";

        var ozet = await Araclar().SiparisOzetiAsync();

        Assert.Equal(3, ozet.ToplamAdet);
        Assert.Equal(35m, ozet.ToplamTutar);
        Assert.Equal(new DurumOzeti("Yeni", 2, 30m), ozet.Durumlar.Single(d => d.Durum == "Yeni"));
        Assert.Equal(new DurumOzeti("Iptal", 0, 0m), ozet.Durumlar.Single(d => d.Durum == "Iptal"));
    }

    [Fact]
    public async Task Listele_en_fazla_istenen_sayida_siparis_doner()
    {
        _api.SiparislerJson = $"[{Siparis(1, "Yeni")},{Siparis(2, "Yeni")},{Siparis(3, "Yeni")}]";

        var siparisler = await Araclar().SiparisleriListeleAsync(adet: 2);

        Assert.Equal(2, siparisler.Count);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1000, 3)]
    public async Task Listele_adedi_sinirlar_icine_ceker(int istenen, int beklenen)
    {
        _api.SiparislerJson = $"[{Siparis(1, "Yeni")},{Siparis(2, "Yeni")},{Siparis(3, "Yeni")}]";

        var siparisler = await Araclar().SiparisleriListeleAsync(adet: istenen);

        Assert.Equal(beklenen, siparisler.Count);
    }
}
