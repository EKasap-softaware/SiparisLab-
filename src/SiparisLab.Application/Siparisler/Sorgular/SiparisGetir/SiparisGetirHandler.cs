using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Application.Siparisler.Sorgular.SiparisGetir;

public class SiparisGetirHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IAktifKullanici _kullanici;

    public SiparisGetirHandler(ISiparisRepository siparisler, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kullanici = kullanici;
    }

    public async Task<SiparisDto?> IsleAsync(SiparisGetirSorgusu sorgu, CancellationToken ct = default)
    {
        var siparis = await _siparisler.YonetilebilirBulAsync(sorgu.Id, _kullanici, ct);
        return siparis is null ? null : SiparisDto.Siparisten(siparis);
    }
}
