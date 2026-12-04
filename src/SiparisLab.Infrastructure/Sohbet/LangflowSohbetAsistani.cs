using System.Net.Http.Json;
using System.Text.Json;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Infrastructure.Sohbet;

public class LangflowSohbetAsistani : ISohbetAsistani
{
    private readonly HttpClient _http;
    private readonly LangflowAyarlari _ayarlar;

    public LangflowSohbetAsistani(HttpClient http, LangflowAyarlari ayarlar)
    {
        _http = http;
        _ayarlar = ayarlar;
    }

    // Ek bilginin yazılacağı özel bileşenin Langflow'daki adı (langflow/siparis-asistani.json).
    private const string HafizaKutusu = "Mongo Hafiza Oku";

    // bilgi: cevapta kullanılacak ek bağlam (sipariş özeti, notlar); sohbet geçmişine yazılmaz.
    public async Task<string> SorAsync(string mesaj, string oturumId, string? bilgi = null, CancellationToken ct = default)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{_ayarlar.Adres}/api/v1/run/{_ayarlar.AkisId}");
        istek.Headers.Add("x-api-key", _ayarlar.ApiAnahtari);
        var govde = new Dictionary<string, object>
        {
            ["input_value"] = mesaj,
            ["input_type"] = "chat",
            ["output_type"] = "chat",
            ["session_id"] = oturumId
        };

        // tweaks: akıştaki bir kutunun alanını yalnızca bu istek için doldurur.
        if (bilgi is not null)
            govde["tweaks"] = new Dictionary<string, object> { [HafizaKutusu] = new { bilgi } };

        istek.Content = JsonContent.Create(govde);

        using var yanit = await _http.SendAsync(istek, ct);
        yanit.EnsureSuccessStatusCode();

        using var json = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync(ct));
        return json.RootElement
            .GetProperty("outputs")[0]
            .GetProperty("outputs")[0]
            .GetProperty("results")
            .GetProperty("message")
            .GetProperty("text")
            .GetString() ?? "";
    }
}
