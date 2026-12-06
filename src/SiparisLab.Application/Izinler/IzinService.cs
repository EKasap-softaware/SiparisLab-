using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Izinler;

// İzin işleri: personel ister ve kendininkini görür; yönetici hepsini görür, onaylar ya da reddeder.
public class IzinService
{
    private readonly IIzinRepository _izinler;
    private readonly IPersonelRepository _personeller;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public IzinService(IIzinRepository izinler, IPersonelRepository personeller, IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _izinler = izinler;
        _personeller = personeller;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    // Herkes yalnızca KENDİ adına izin ister: kimin istediği formdan değil oturumdan gelir.
    public async Task<IzinDto> TalepOlusturAsync(IzinTalebiIstegi istek, CancellationToken ct = default)
    {
        var personel = await _personeller.KullaniciyaGoreBulAsync(_kullanici.GirisYapmisId(), ct)
            ?? throw new YetkiHatasi("İzin talebi açmak için personel kaydın olmalı.");

        var izin = new IzinTalebi(personel, istek.Baslangic, istek.Bitis, istek.Aciklama);
        if (await _izinler.CakisanVarMiAsync(personel.Id, izin.Baslangic, izin.Bitis, ct))
            throw new DomainHatasi("Bu tarihlerle çakışan bir izin talebin zaten var.");

        _izinler.Ekle(izin);
        await _kayit.SaveChangesAsync(ct);
        return IzinDto.Izinden(izin);
    }

    public async Task<List<IzinDto>> ListeleAsync(IzinDurumu? durum = null, CancellationToken ct = default)
    {
        var id = _kullanici.GirisYapmisId();
        var izinler = await _izinler.ListeleAsync(_kullanici.AdminMi ? null : id, durum, ct);
        return izinler.Select(IzinDto.Izinden).ToList();
    }

    // false: böyle bir talep yok.
    public Task<bool> OnaylaAsync(Guid id, CancellationToken ct = default) => SonuclandirAsync(id, i => i.Onayla(), ct);

    public Task<bool> ReddetAsync(Guid id, CancellationToken ct = default) => SonuclandirAsync(id, i => i.Reddet(), ct);

    private async Task<bool> SonuclandirAsync(Guid id, Action<IzinTalebi> karar, CancellationToken ct)
    {
        _kullanici.AdminOlmali();

        var izin = await _izinler.BulAsync(id, ct);
        if (izin is null)
            return false;

        karar(izin);
        // Tek kayıt: yeni durum ve "izin sonuçlandı" olayı (outbox) birlikte yazılır.
        await _kayit.SaveChangesAsync(ct);
        return true;
    }
}
