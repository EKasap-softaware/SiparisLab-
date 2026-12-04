using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;

public class SiparisOlusturHandler
{
    private readonly ISiparisRepository _siparisler;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;
    private readonly SiparisOlusturValidator _dogrulayici;

    public SiparisOlusturHandler(
        ISiparisRepository siparisler, IUnitOfWork kayit, IAktifKullanici kullanici, SiparisOlusturValidator dogrulayici)
    {
        _siparisler = siparisler;
        _kayit = kayit;
        _kullanici = kullanici;
        _dogrulayici = dogrulayici;
    }

    public async Task<SiparisDto> IsleAsync(SiparisOlusturKomutu komut, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        _dogrulayici.Dogrula(komut);

        // Müşteri adı formdan değil hesaptan gelir.
        var siparis = new Siparis(musteriId, _kullanici.AdSoyad ?? "", komut.Tutar);
        _siparisler.Ekle(siparis);

        // Tek kayıt: sipariş ve "sipariş oluşturuldu" olayı (outbox) birlikte yazılır.
        await _kayit.SaveChangesAsync(ct);
        return SiparisDto.Siparisten(siparis);
    }
}
