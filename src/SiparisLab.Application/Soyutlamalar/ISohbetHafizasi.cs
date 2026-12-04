namespace SiparisLab.Application.Soyutlamalar;

public interface ISohbetHafizasi
{
    Task<IReadOnlyList<string>> NotlariGetirAsync(string kullaniciId, CancellationToken ct = default);
    Task NotEkleAsync(string kullaniciId, string not, CancellationToken ct = default);
    Task HepsiniSilAsync(string kullaniciId, CancellationToken ct = default);
}
