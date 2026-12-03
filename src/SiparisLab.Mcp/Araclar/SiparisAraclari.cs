using System.ComponentModel;
using ModelContextProtocol.Server;
using SiparisLab.Mcp.Istemci;

namespace SiparisLab.Mcp.Araclar;

public record DurumOzeti(string Durum, int Adet, decimal Toplam);

public record SiparisOzeti(int ToplamAdet, decimal ToplamTutar, List<DurumOzeti> Durumlar);

// Yapay zekâya sunulan araçlar. Bilerek yalnızca okuma: model sipariş açamaz, ödeyemez, silemez.
// [Description] metinleri modele gider; hangi aracı ne zaman çağıracağını buradan anlar.
[McpServerToolType]
public class SiparisAraclari
{
    private const int EnFazla = 100;

    private readonly SiparisApiIstemcisi _api;

    public SiparisAraclari(SiparisApiIstemcisi api) => _api = api;

    [McpServerTool(Name = "siparisleri_listele", ReadOnly = true)]
    [Description("Giriş yapılan hesabın görebildiği siparişleri en yeniden eskiye listeler.")]
    public async Task<List<SiparisBilgisi>> SiparisleriListeleAsync(
        [Description("İsteğe bağlı durum filtresi: Yeni, Odendi ya da Iptal")] string? durum = null,
        [Description("En fazla kaç sipariş dönsün (1-100)")] int adet = 20,
        CancellationToken ct = default)
    {
        var siparisler = await _api.SiparisleriGetirAsync(durum, ct);
        return siparisler
            .OrderByDescending(s => s.OlusturmaTarihi)
            .Take(Math.Clamp(adet, 1, EnFazla))
            .ToList();
    }

    [McpServerTool(Name = "siparis_ozeti", ReadOnly = true)]
    [Description("Sipariş sayısını ve tutar toplamlarını duruma göre verir. 'Kaç sipariş', 'toplam ne kadar' sorularında kullan.")]
    public async Task<SiparisOzeti> SiparisOzetiAsync(CancellationToken ct = default)
    {
        var siparisler = await _api.SiparisleriGetirAsync(ct: ct);

        // Sayma ve toplama kodda yapılır; modele hazır sayı verilir.
        var durumlar = new[] { "Yeni", "Odendi", "Iptal" }
            .Select(d =>
            {
                var secilen = siparisler.Where(s => s.Durum == d).ToList();
                return new DurumOzeti(d, secilen.Count, secilen.Sum(s => s.Tutar));
            })
            .ToList();

        return new SiparisOzeti(siparisler.Count, siparisler.Sum(s => s.Tutar), durumlar);
    }
}
