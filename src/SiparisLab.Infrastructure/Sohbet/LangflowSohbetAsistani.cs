using System.Net.Http.Json;
using System.Text.Json;
using SiparisLab.Application.Arayuzler;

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

    public async Task<string> SorAsync(string mesaj, string oturumId, CancellationToken ct = default)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{_ayarlar.Adres}/api/v1/run/{_ayarlar.AkisId}");
        istek.Headers.Add("x-api-key", _ayarlar.ApiAnahtari);
        istek.Content = JsonContent.Create(new
        {
            input_value = mesaj,
            input_type = "chat",
            output_type = "chat",
            session_id = oturumId
        });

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