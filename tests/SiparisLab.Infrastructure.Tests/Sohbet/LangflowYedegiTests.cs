using System.Text.Json;

namespace SiparisLab.Infrastructure.Tests.Sohbet;

// Langflow akışının yedeği elle yenilenir; bu testler bozuk ya da sır içeren bir yedeğin birleşmesini engeller.
public class LangflowYedegiTests
{
    private static List<JsonElement> Sablonlar()
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor is not null && !File.Exists(Path.Combine(klasor.FullName, "SiparisLab.sln")))
            klasor = klasor.Parent;
        Assert.NotNull(klasor);

        using var belge = JsonDocument.Parse(File.ReadAllText(Path.Combine(klasor.FullName, "langflow", "siparis-asistani.json")));
        return belge.RootElement.GetProperty("data").GetProperty("nodes").EnumerateArray()
            .Where(n => n.GetProperty("data").TryGetProperty("node", out var d) && d.TryGetProperty("template", out _))
            .Select(n => n.GetProperty("data").GetProperty("node").Clone())
            .ToList();
    }

    [Fact]
    public void Yedekte_gizli_alanlar_bostur()
    {
        var dolu = new List<string>();
        foreach (var dugum in Sablonlar())
            foreach (var alan in dugum.GetProperty("template").EnumerateObject())
            {
                if (alan.Value.ValueKind != JsonValueKind.Object)
                    continue;
                var gizli = alan.Name is "api_key" or "sifre"
                    || (alan.Value.TryGetProperty("password", out var p) && p.ValueKind == JsonValueKind.True);
                // load_from_db: değer bir sır değil, Langflow genel değişkeninin adı (ör. LITELLM_VIRTUAL_KEY).
                var degiskenAdi = alan.Value.TryGetProperty("load_from_db", out var d) && d.ValueKind == JsonValueKind.True;
                if (gizli && !degiskenAdi && alan.Value.TryGetProperty("value", out var v)
                    && v.ValueKind == JsonValueKind.String && v.GetString() != "")
                    dolu.Add(alan.Name);   // değer değil yalnızca alan adı: sır test çıktısına düşmesin
            }

        Assert.Empty(dolu);
    }

    // LangflowSohbetAsistani sipariş bilgisini bu bileşenin bu alanına yazar.
    [Fact]
    public void Web_in_yazdigi_bilesen_ve_alan_akista_vardir()
        => Assert.Contains(Sablonlar(), d =>
            d.GetProperty("display_name").GetString() == "Mongo Hafiza Oku"
            && d.GetProperty("template").TryGetProperty("bilgi", out _));
}
