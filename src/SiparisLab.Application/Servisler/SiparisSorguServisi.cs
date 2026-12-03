using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;

namespace SiparisLab.Application.Servisler;

public class SiparisSorguServisi
{
    private readonly ISiparisOkuyucu _okuyucu;
    private readonly IAktifKullanici _kullanici;

    public SiparisSorguServisi(ISiparisOkuyucu okuyucu, IAktifKullanici kullanici)
    {
        _okuyucu = okuyucu;
        _kullanici = kullanici;
    }

    // Başkasının siparişi "yok" (null) döner: 403 yerine 404, böylece siparişin var olduğu bile sızmaz.
    public async Task<Siparis?> GetirAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await _okuyucu.IdIleGetirAsync(id, ct);
        return siparis is not null && _kullanici.SiparisiYonetebilir(siparis) ? siparis : null;
    }

    public Task<List<Siparis>> ListeleAsync(SiparisDurumu? durum = null, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        return _okuyucu.ListeleAsync(durum, _kullanici.AdminMi ? null : musteriId, ct);
    }

    public Task<Sayfa<Siparis>> SayfaGetirAsync(SiparisDurumu? durum, SayfaIstegi istek, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        return _okuyucu.SayfaGetirAsync(durum, _kullanici.AdminMi ? null : musteriId, istek, ct);
    }
}
