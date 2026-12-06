using SiparisLab.Application.Interfaces;

namespace SiparisLab.Application.Bildirimler;

// Api/Web tarafı: bildirimleri gösterir.
public class BildirimService
{
    private readonly IBildirimRepository _bildirimler;
    private readonly IAktifKullanici _kullanici;

    public BildirimService(IBildirimRepository bildirimler, IAktifKullanici kullanici)
    {
        _bildirimler = bildirimler;
        _kullanici = kullanici;
    }

    // Herkes (yönetici dahil) yalnızca kendi bildirimlerini görür.
    public async Task<List<BildirimDto>> ListeleAsync(int enFazla = 50, CancellationToken ct = default)
    {
        var bildirimler = await _bildirimler.ListeleAsync(_kullanici.GirisYapmisId(), enFazla, ct);
        return bildirimler.Select(b => new BildirimDto(b.Metin, b.OlusturmaTarihi)).ToList();
    }
}
