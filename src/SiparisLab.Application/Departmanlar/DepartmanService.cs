using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;
using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Departmanlar;

// Departman işleri: yalnızca yönetici.
public class DepartmanService
{
    private readonly IDepartmanRepository _departmanlar;
    private readonly IUnitOfWork _kayit;
    private readonly IAktifKullanici _kullanici;

    public DepartmanService(IDepartmanRepository departmanlar, IUnitOfWork kayit, IAktifKullanici kullanici)
    {
        _departmanlar = departmanlar;
        _kayit = kayit;
        _kullanici = kullanici;
    }

    public async Task<DepartmanDto> OlusturAsync(DepartmanOlusturIstegi istek, CancellationToken ct = default)
    {
        _kullanici.AdminOlmali();

        var departman = new Departman(istek.Ad);
        if (await _departmanlar.AdVarMiAsync(departman.Ad, ct))
            throw new DomainHatasi("Bu adda bir departman zaten var.");

        _departmanlar.Ekle(departman);
        await _kayit.SaveChangesAsync(ct);
        return new DepartmanDto(departman.Id, departman.Ad);
    }

    public async Task<List<DepartmanDto>> ListeleAsync(CancellationToken ct = default)
    {
        _kullanici.AdminOlmali();

        var departmanlar = await _departmanlar.ListeleAsync(ct);
        return departmanlar.Select(d => new DepartmanDto(d.Id, d.Ad)).ToList();
    }
}
