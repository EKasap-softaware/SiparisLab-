namespace SiparisLab.Application.Soyutlamalar;

// Yapılan değişiklikleri tek seferde kaydeder: ya hepsi ya hiçbiri.
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
