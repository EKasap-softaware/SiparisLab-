namespace SiparisLab.Mcp.Istemci;

// Giriş bilgisi ortam değişkenlerinden gelir; koda ya da .mcp.json'a şifre yazılmaz.
public class McpAyarlari
{
    public string ApiAdresi { get; set; } = "http://localhost:5213";
    public string Eposta { get; set; } = "";
    public string Sifre { get; set; } = "";

    public static McpAyarlari OrtamDegiskenlerinden()
    {
        var ayarlar = new McpAyarlari
        {
            Eposta = Environment.GetEnvironmentVariable("SIPARISLAB_EPOSTA") ?? "",
            Sifre = Environment.GetEnvironmentVariable("SIPARISLAB_SIFRE") ?? ""
        };
        var adres = Environment.GetEnvironmentVariable("SIPARISLAB_API_ADRESI");
        if (!string.IsNullOrWhiteSpace(adres))
            ayarlar.ApiAdresi = adres;
        return ayarlar;
    }
}
