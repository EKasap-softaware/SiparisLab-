using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;

public class SiparisleriListeleHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IAktifKullanici _kullanici;

    public SiparisleriListeleHandler(ISiparisRepository siparisler, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kullanici = kullanici;
    }

    // Müşteri yalnızca kendi siparişlerini, yönetici hepsini görür.
    public async Task<List<SiparisDto>> IsleAsync(SiparisleriListeleSorgusu sorgu, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        var siparisler = await _siparisler.ListeleAsync(_kullanici.AdminMi ? null : musteriId, sorgu.Durum, ct);
        return siparisler.Select(SiparisDto.Siparisten).ToList();
    }
}
