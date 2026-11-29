// src/SiparisLab.Application/SiparisServisi.cs
using SiparisLab.Domain;

namespace SiparisLab.Application;

public class SiparisServisi
{
    private readonly ISiparisYazici _yazici;
    private readonly ISiparisOlayYayinlayici _yayinlayici;

    public SiparisServisi(ISiparisYazici yazici, ISiparisOlayYayinlayici yayinlayici)
    {
        _yazici = yazici;
        _yayinlayici = yayinlayici;
    }

    public async Task<Siparis> SiparisOlusturAsync(string musteriAdi, decimal tutar, CancellationToken ct = default)
    {
        var siparis = new Siparis(musteriAdi, tutar);

        await _yazici.EkleAsync(siparis, ct);
        await _yayinlayici.YayinlaAsync(
            new SiparisOlusturuldu(siparis.Id, siparis.MusteriAdi, siparis.Tutar, siparis.OlusturmaTarihi), ct);

        return siparis;
    }
}