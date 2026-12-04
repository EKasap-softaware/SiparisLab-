using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;

public class SiparisSayfasiGetirHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IAktifKullanici _kullanici;

    public SiparisSayfasiGetirHandler(ISiparisRepository siparisler, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kullanici = kullanici;
    }

    public async Task<Sayfa<SiparisDto>> IsleAsync(SiparisSayfasiGetirSorgusu sorgu, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        var sayfa = await _siparisler.SayfaGetirAsync(
            _kullanici.AdminMi ? null : musteriId, sorgu.Durum, sorgu.Istek, ct);

        return new Sayfa<SiparisDto>(
            sayfa.Ogeler.Select(SiparisDto.Siparisten).ToList(), sayfa.No, sayfa.Boyut, sayfa.ToplamKayit);
    }
}
