using System.Net;
using SiparisLab.Infrastructure.Sohbet;

namespace SiparisLab.Infrastructure.Tests.Sohbet;

public class LangflowSohbetAsistaniTests
{
    // Gerçek Langflow yerine geçer: gelen isteği saklar, istediğimiz yanıtı döner.
    private class SahteLangflow(HttpStatusCode kod, string govde) : HttpMessageHandler
    {
        public HttpRequestMessage? Istek;
        public string IstekGovdesi = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage istek, CancellationToken ct)
        {
            Istek = istek;
            IstekGovdesi = await istek.Content!.ReadAsStringAsync(ct);
            return new HttpResponseMessage(kod) { Content = new StringContent(govde) };
        }
    }

    private static LangflowSohbetAsistani Olustur(SahteLangflow sahte) =>
        new(new HttpClient(sahte), new LangflowAyarlari { AkisId = "akis-1", ApiAnahtari = "deneme" });

    [Fact]
    public async Task SorAsync_mesaji_ve_oturumu_gonderir_cevabi_doner()
    {
        var sahte = new SahteLangflow(HttpStatusCode.OK,
            """{"outputs":[{"outputs":[{"results":{"message":{"text":"Merhaba!"}}}]}]}""");

        var cevap = await Olustur(sahte).SorAsync("selam", "kullanici-7");

        Assert.Equal("Merhaba!", cevap);
        Assert.Equal("http://localhost:7860/api/v1/run/akis-1", sahte.Istek!.RequestUri!.ToString());
        Assert.Equal("deneme", sahte.Istek.Headers.GetValues("x-api-key").Single());
        Assert.Contains("\"session_id\":\"kullanici-7\"", sahte.IstekGovdesi);
    }

    [Fact]
    public async Task Langflow_hata_donerse_istisna_firlatir()
    {
        var sahte = new SahteLangflow(HttpStatusCode.InternalServerError, "{}");

        await Assert.ThrowsAsync<HttpRequestException>(() => Olustur(sahte).SorAsync("selam", "kullanici-7"));
    }

    [Fact]
    public async Task SorAsync_bilgi_verilirse_hafiza_kutusuna_tweak_olarak_gonderir()
    {
        var sahte = new SahteLangflow(HttpStatusCode.OK,
            """{"outputs":[{"outputs":[{"results":{"message":{"text":"ok"}}}]}]}""");

        await Olustur(sahte).SorAsync("selam", "kullanici-7", "siparis-ozeti");

        Assert.Contains("\"tweaks\":{\"Mongo Hafiza Oku\":{\"bilgi\":\"siparis-ozeti\"}}", sahte.IstekGovdesi);
        Assert.Contains("\"input_value\":\"selam\"", sahte.IstekGovdesi);   // soru degismez, gecmise temiz yazilir
    }
}
