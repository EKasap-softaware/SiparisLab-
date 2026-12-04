using System.Net;
using System.Text;

namespace SiparisLab.Infrastructure.Tests.Mcp;

// Gerçek Api yerine geçer: gelen istekleri kaydeder, hazır cevap döner. Ağ ve veritabanı gerekmez.
internal class SahteApi : HttpMessageHandler
{
    public List<(string Yol, string? Token)> Istekler { get; } = [];
    public HttpStatusCode GirisKodu { get; set; } = HttpStatusCode.OK;
    public string SiparislerJson { get; set; } = "[]";

    // İlk sipariş isteğine 401 döner: süresi dolmuş token'ı taklit eder.
    public bool IlkSiparisIstegiReddedilsin { get; set; }

    private int _girisSayisi;

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken ct)
    {
        var yol = istek.RequestUri!.PathAndQuery;
        Istekler.Add((yol, istek.Headers.Authorization?.Parameter));

        if (yol == "/api/hesap/giris")
        {
            _girisSayisi++;
            return Yanit(GirisKodu, $$"""{"token":"token-{{_girisSayisi}}","gecerlilikSonu":"2099-01-01T00:00:00Z"}""");
        }

        if (IlkSiparisIstegiReddedilsin)
        {
            IlkSiparisIstegiReddedilsin = false;
            return Yanit(HttpStatusCode.Unauthorized, "{}");
        }

        return Yanit(HttpStatusCode.OK, SiparislerJson);
    }

    private static Task<HttpResponseMessage> Yanit(HttpStatusCode kod, string govde)
        => Task.FromResult(new HttpResponseMessage(kod)
        {
            Content = new StringContent(govde, Encoding.UTF8, "application/json")
        });
}
