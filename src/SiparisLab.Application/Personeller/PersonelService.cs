using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Application.Personeller;

// Personel işleri: yalnızca yönetici.
public class PersonelService
{
    private readonly IPersonelRepository _personeller;
    private readonly IDepartmanRepository _departmanlar;
    private readonly IKullaniciHesaplari _hesaplar;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public PersonelService(
        IPersonelRepository personeller, IDepartmanRepository departmanlar, IKullaniciHesaplari hesaplar,
        IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _personeller = personeller;
        _departmanlar = departmanlar;
        _hesaplar = hesaplar;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    // Giriş hesabı ve personel kaydı birlikte açılır.
    public async Task<Guid> OlusturAsync(PersonelOlusturIstegi istek, CancellationToken ct = default)
    {
        _kullanici.AdminOlmali();
        await DogrulaAsync(istek, ct);

        var kullaniciId = await _hesaplar.PersonelHesabiAcAsync(istek.AdSoyad.Trim(), istek.Eposta.Trim(), istek.Sifre, ct);
        try
        {
            var personel = YeniPersonel(kullaniciId, istek);
            _personeller.Ekle(personel);
            await _kayit.SaveChangesAsync(ct);
            return personel.Id;
        }
        catch
        {
            await _hesaplar.SilAsync(kullaniciId);   // yarım kayıt kalmasın
            throw;
        }
    }

    public async Task<List<PersonelDto>> ListeleAsync(CancellationToken ct = default)
    {
        _kullanici.AdminOlmali();

        var departmanAdlari = (await _departmanlar.ListeleAsync(ct)).ToDictionary(d => d.Id, d => d.Ad);
        var personeller = await _personeller.ListeleAsync(ct);
        return personeller
            .Select(p => new PersonelDto(
                p.Id, p.AdSoyad, departmanAdlari.GetValueOrDefault(p.DepartmanId, "-"), p.Unvan, p.IseGirisTarihi))
            .ToList();
    }

    // Hesap açılmadan ÖNCE her şey kontrol edilir.
    private async Task DogrulaAsync(PersonelOlusturIstegi istek, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(istek.Eposta))
            throw new DomainHatasi("E-posta zorunlu.");
        if (string.IsNullOrWhiteSpace(istek.Sifre))
            throw new DomainHatasi("Şifre zorunlu.");

        _ = YeniPersonel("deneme", istek);   // Domain kurallarının hepsi burada çalışır
        if (!await _departmanlar.VarMiAsync(istek.DepartmanId, ct))
            throw new DomainHatasi("Departman bulunamadı.");
    }

    private static Personel YeniPersonel(string kullaniciId, PersonelOlusturIstegi istek)
        => new(kullaniciId, istek.AdSoyad, istek.DepartmanId, istek.Unvan, istek.IseGirisTarihi);
}
