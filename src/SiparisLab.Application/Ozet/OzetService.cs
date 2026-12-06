using System.Globalization;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Izinler;
using SiparisLab.Application.Siparisler;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Ozet;

// Ana sayfa özeti. Yeni kural yok: mevcut servisler kimin neyi göreceğine zaten karar veriyor
// (yönetici hepsini, diğerleri yalnızca kendininkini), bu servis onların sonuçlarını sayar.
public class OzetService
{
    private const int GosterilecekAy = 6;
    private const int SonSiparisSayisi = 5;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly SiparisService _siparisler;
    private readonly IzinService _izinler;
    private readonly IPersonelRepository _personeller;
    private readonly IDepartmanRepository _departmanlar;
    private readonly IAktifKullanici _kullanici;

    public OzetService(
        SiparisService siparisler, IzinService izinler,
        IPersonelRepository personeller, IDepartmanRepository departmanlar, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _izinler = izinler;
        _personeller = personeller;
        _departmanlar = departmanlar;
        _kullanici = kullanici;
    }

    public async Task<OzetDto> GetirAsync(DateTime? simdi = null, CancellationToken ct = default)
    {
        var bugun = simdi ?? DateTime.UtcNow;
        var siparisler = await _siparisler.ListeleAsync(ct: ct); // en yeni başta
        var bekleyenIzin = (await _izinler.ListeleAsync(IzinDurumu.Bekliyor, ct)).Count;

        int? personel = null, departman = null;
        if (_kullanici.AdminMi)
        {
            personel = (await _personeller.ListeleAsync(ct)).Count;
            departman = (await _departmanlar.ListeleAsync(ct)).Count;
        }

        var odenenler = siparisler.Where(s => s.Durum == SiparisDurumu.Odendi).ToList();

        // Son 6 ay, eskiden yeniye. Siparişi olmayan ay da 0 TL ile görünür (grafikte boşluk kalmasın).
        var aylar = Enumerable.Range(0, GosterilecekAy)
            .Select(i => new DateTime(bugun.Year, bugun.Month, 1).AddMonths(i - (GosterilecekAy - 1)))
            .Select(ay => new AylikCiro(
                ay.ToString("MMM yy", Turkce),
                odenenler.Where(s => s.OlusturmaTarihi.Year == ay.Year && s.OlusturmaTarihi.Month == ay.Month).Sum(s => s.Tutar)))
            .ToList();

        return new OzetDto(
            siparisler.Count,
            siparisler.Count(s => s.Durum == SiparisDurumu.Yeni),
            odenenler.Count,
            siparisler.Count(s => s.Durum == SiparisDurumu.Iptal),
            odenenler.Sum(s => s.Tutar),
            bekleyenIzin,
            personel,
            departman,
            aylar,
            siparisler.Take(SonSiparisSayisi).ToList());
    }
}
