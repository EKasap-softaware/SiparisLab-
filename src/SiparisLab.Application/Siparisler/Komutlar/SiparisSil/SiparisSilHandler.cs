using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Siparisler.Komutlar.SiparisSil;

public class SiparisSilHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public SiparisSilHandler(ISiparisRepository siparisler, IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    public async Task<bool> IsleAsync(SiparisSilKomutu komut, CancellationToken ct = default)
    {
        // Önce yetki: müşteri bir siparişin var olup olmadığını silme denemesiyle öğrenemesin.
        if (!_kullanici.AdminMi)
            throw new YetkiHatasi("Sipariş silme yetkisi yalnızca yöneticidedir.");

        var siparis = await _siparisler.BulAsync(komut.Id, ct);
        if (siparis is null)
            return false;

        siparis.SilinmeyiDogrula();
        _siparisler.Sil(siparis);
        await _kayit.SaveChangesAsync(ct);
        return true;
    }
}
