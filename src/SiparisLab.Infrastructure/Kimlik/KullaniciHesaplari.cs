using Microsoft.AspNetCore.Identity;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Ortak;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Kimlik;

// IKullaniciHesaplari'nın ASP.NET Identity ile yapılmış hali.
public class KullaniciHesaplari : IKullaniciHesaplari
{
    private readonly UserManager<Kullanici> _kullanicilar;
    private readonly SiparisDbContext _db;

    public KullaniciHesaplari(UserManager<Kullanici> kullanicilar, SiparisDbContext db)
    {
        _kullanicilar = kullanicilar;
        _db = db;
    }

    public async Task<string> PersonelHesabiAcAsync(string adSoyad, string eposta, string sifre, CancellationToken ct = default)
    {
        var kullanici = new Kullanici { UserName = eposta, Email = eposta, AdSoyad = adSoyad };
        Kontrol(await _kullanicilar.CreateAsync(kullanici, sifre));

        var rol = await _kullanicilar.AddToRoleAsync(kullanici, Roller.Personel);
        if (!rol.Succeeded)
        {
            await _kullanicilar.DeleteAsync(kullanici);
            Kontrol(rol);
        }

        return kullanici.Id;
    }

    public async Task SilAsync(string kullaniciId)
    {
        // Yazılamayan personel kaydı hâlâ listede: temizlenmezse silme sırasında yeniden yazılmaya çalışılır.
        _db.ChangeTracker.Clear();

        var kullanici = await _kullanicilar.FindByIdAsync(kullaniciId);
        if (kullanici is not null)
            await _kullanicilar.DeleteAsync(kullanici);
    }

    private static void Kontrol(IdentityResult sonuc)
    {
        if (!sonuc.Succeeded)
            throw new DomainHatasi(string.Join(" ", sonuc.Errors.Select(e => e.Description).Distinct()));
    }
}
