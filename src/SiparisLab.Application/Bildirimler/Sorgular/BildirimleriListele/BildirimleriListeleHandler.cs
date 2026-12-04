using SiparisLab.Application.Bildirimler.Dtolar;
using SiparisLab.Application.Soyutlamalar;

namespace SiparisLab.Application.Bildirimler.Sorgular.BildirimleriListele;

public class BildirimleriListeleHandler
{
    private readonly IBildirimRepository _bildirimler;
    private readonly IAktifKullanici _kullanici;

    public BildirimleriListeleHandler(IBildirimRepository bildirimler, IAktifKullanici kullanici)
    {
        _bildirimler = bildirimler;
        _kullanici = kullanici;
    }

    // Herkes (yönetici dahil) yalnızca kendi bildirimlerini görür.
    public async Task<List<BildirimDto>> IsleAsync(BildirimleriListeleSorgusu sorgu, CancellationToken ct = default)
    {
        var bildirimler = await _bildirimler.ListeleAsync(_kullanici.GirisYapmisId(), sorgu.EnFazla, ct);
        return bildirimler.Select(b => new BildirimDto(b.Metin, b.OlusturmaTarihi)).ToList();
    }
}
