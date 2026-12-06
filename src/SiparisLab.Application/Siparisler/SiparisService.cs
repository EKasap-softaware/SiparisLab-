using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Siparisler;

// Siparişle ilgili bütün işler. Yönetici her siparişi, diğerleri yalnızca kendi siparişlerini yönetir.
public class SiparisService
{
    private readonly ISiparisRepository _siparisler;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public SiparisService(ISiparisRepository siparisler, IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _siparisler = siparisler;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    public async Task<SiparisDto> OlusturAsync(SiparisOlusturIstegi istek, CancellationToken ct = default)
    {
        // Müşteri adı formdan değil hesaptan gelir. Tutar kuralı Domain'de.
        var siparis = new Siparis(_kullanici.GirisYapmisId(), _kullanici.AdSoyad ?? "", istek.Tutar);
        _siparisler.Ekle(siparis);

        // Tek kayıt: sipariş ve "sipariş oluşturuldu" olayı (outbox) birlikte yazılır.
        await _kayit.SaveChangesAsync(ct);
        return SiparisDto.Siparisten(siparis);
    }

    public async Task<SiparisDto?> GetirAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await KendiSiparisiniBulAsync(id, ct);
        return siparis is null ? null : SiparisDto.Siparisten(siparis);
    }

    public async Task<List<SiparisDto>> ListeleAsync(SiparisDurumu? durum = null, CancellationToken ct = default)
    {
        var siparisler = await _siparisler.ListeleAsync(MusteriFiltresi(), durum, ct);
        return siparisler.Select(SiparisDto.Siparisten).ToList();
    }

    public async Task<Sayfa<SiparisDto>> SayfaGetirAsync(
        SiparisDurumu? durum, SayfaIstegi istek, CancellationToken ct = default)
    {
        var sayfa = await _siparisler.SayfaGetirAsync(MusteriFiltresi(), durum, istek, ct);
        return new Sayfa<SiparisDto>(
            sayfa.Ogeler.Select(SiparisDto.Siparisten).ToList(), sayfa.No, sayfa.Boyut, sayfa.ToplamKayit);
    }

    // false: sipariş yok ya da bu kişinin değil.
    public async Task<bool> OdeAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await KendiSiparisiniBulAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.Ode();
        await _kayit.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> IptalEtAsync(Guid id, CancellationToken ct = default)
    {
        var siparis = await KendiSiparisiniBulAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.IptalEt();
        await _kayit.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> SilAsync(Guid id, CancellationToken ct = default)
    {
        // Önce yetki: müşteri bir siparişin var olup olmadığını silme denemesiyle öğrenemesin.
        if (!_kullanici.AdminMi)
            throw new YetkiHatasi("Sipariş silme yetkisi yalnızca yöneticidedir.");

        var siparis = await _siparisler.BulAsync(id, ct);
        if (siparis is null)
            return false;

        siparis.SilinmeyiDogrula();
        _siparisler.Sil(siparis);
        await _kayit.SaveChangesAsync(ct);
        return true;
    }

    // null = herkesin siparişleri (yalnızca yönetici).
    private string? MusteriFiltresi()
    {
        var id = _kullanici.GirisYapmisId();
        return _kullanici.AdminMi ? null : id;
    }

    // Başkasının siparişi "yok" (null) döner: böylece siparişin var olduğu bile sızmaz.
    private async Task<Siparis?> KendiSiparisiniBulAsync(Guid id, CancellationToken ct)
    {
        var siparis = await _siparisler.BulAsync(id, ct);
        return siparis is not null && (_kullanici.AdminMi || siparis.SahibiMi(_kullanici.Id)) ? siparis : null;
    }
}
