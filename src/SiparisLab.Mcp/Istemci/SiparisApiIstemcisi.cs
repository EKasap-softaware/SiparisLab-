using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ModelContextProtocol;

namespace SiparisLab.Mcp.Istemci;

// Api'ye giriş yapar ve siparişleri okur. Yetki kuralı burada yok: Api kimin ne göreceğine karar verir.
// McpException mesajı yapay zekâ istemcisine olduğu gibi gösterilir; bu yüzden içine sır yazılmaz.
public class SiparisApiIstemcisi
{
    private static readonly string[] GecerliDurumlar = ["Yeni", "Odendi", "Iptal"];

    private readonly HttpClient _http;
    private readonly McpAyarlari _ayarlar;
    private string? _token;

    public SiparisApiIstemcisi(HttpClient http, McpAyarlari ayarlar)
    {
        _http = http;
        _ayarlar = ayarlar;
    }

    public async Task<List<SiparisBilgisi>> SiparisleriGetirAsync(string? durum = null, CancellationToken ct = default)
    {
        var adres = "/api/siparisler";
        if (!string.IsNullOrWhiteSpace(durum))
        {
            // Modelden gelen metin adrese ancak bilinen bir değerse eklenir.
            var gecerli = GecerliDurumlar.FirstOrDefault(d => d.Equals(durum, StringComparison.OrdinalIgnoreCase))
                ?? throw new McpException($"Geçersiz durum. Geçerli değerler: {string.Join(", ", GecerliDurumlar)}");
            adres += $"?durum={gecerli}";
        }

        try
        {
            var yanit = await GonderAsync(adres, ct);

            // Token'ın süresi dolmuş olabilir: bir kez yeniden giriş yap.
            if (yanit.StatusCode == HttpStatusCode.Unauthorized)
            {
                yanit.Dispose();
                _token = null;
                yanit = await GonderAsync(adres, ct);
            }

            using (yanit)
            {
                if (!yanit.IsSuccessStatusCode)
                    throw new McpException($"Api siparişleri vermedi (HTTP {(int)yanit.StatusCode}).");

                return await yanit.Content.ReadFromJsonAsync<List<SiparisBilgisi>>(ct) ?? [];
            }
        }
        catch (HttpRequestException)
        {
            throw new McpException($"Api'ye ulaşılamadı ({_ayarlar.ApiAdresi}). SiparisLab.Api çalışıyor mu?");
        }
    }

    private async Task<HttpResponseMessage> GonderAsync(string adres, CancellationToken ct)
    {
        _token ??= await GirisYapAsync(ct);
        using var istek = new HttpRequestMessage(HttpMethod.Get, adres);
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);
        return await _http.SendAsync(istek, ct);
    }

    private async Task<string> GirisYapAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_ayarlar.Eposta) || string.IsNullOrWhiteSpace(_ayarlar.Sifre))
            throw new McpException("Giriş bilgisi yok. SIPARISLAB_EPOSTA ve SIPARISLAB_SIFRE ortam değişkenlerini tanımla.");

        using var yanit = await _http.PostAsJsonAsync("/api/hesap/giris",
            new { eposta = _ayarlar.Eposta, sifre = _ayarlar.Sifre }, ct);

        if (!yanit.IsSuccessStatusCode)
            throw new McpException($"Api'ye giriş yapılamadı (HTTP {(int)yanit.StatusCode}). E-posta ve şifreyi kontrol et.");

        var govde = await yanit.Content.ReadFromJsonAsync<GirisCevabi>(ct);
        return govde?.Token ?? throw new McpException("Api giriş cevabında token yok.");
    }

    private record GirisCevabi(string Token);
}
