using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;

namespace SiparisLab.Application.Denetim;

public record DenetimDto(Guid Id, string KullaniciAdi, string Islem, string Varlik, Guid VarlikId, string Ozet, DateTime Tarih);

// Denetim kaydını yalnızca yönetici okur. Kayıtları yazan Application değil, veritabanı katmanıdır (her kayıtta otomatik).
public class DenetimService
{
    private readonly IDenetimRepository _kayitlar;
    private readonly IAktifKullanici _kullanici;

    public DenetimService(IDenetimRepository kayitlar, IAktifKullanici kullanici)
    {
        _kayitlar = kayitlar;
        _kullanici = kullanici;
    }

    public async Task<Sayfa<DenetimDto>> SayfaGetirAsync(SayfaIstegi istek, CancellationToken ct = default)
    {
        _kullanici.AdminOlmali();

        var sayfa = await _kayitlar.SayfaGetirAsync(istek, ct);
        var ogeler = sayfa.Ogeler
            .Select(k => new DenetimDto(k.Id, k.KullaniciAdi, k.Islem, k.Varlik, k.VarlikId, k.Ozet, k.Tarih))
            .ToList();
        return new Sayfa<DenetimDto>(ogeler, sayfa.No, sayfa.Boyut, sayfa.ToplamKayit);
    }
}
