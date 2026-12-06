namespace SiparisLab.Application.Interfaces;

// Kullanıcının uzun süreli notu. Id: silerken hangi notun kastedildiğini belirtmek için.
public record HafizaNotu(string Id, string Metin);

public interface ISohbetHafizasi
{
    Task<IReadOnlyList<HafizaNotu>> NotlariGetirAsync(string kullaniciId, CancellationToken ct = default);
    // false: aynı not zaten kayıtlı, tekrar eklenmedi.
    Task<bool> NotEkleAsync(string kullaniciId, string not, CancellationToken ct = default);
    // false: böyle bir not yok (ya da başkasının).
    Task<bool> NotSilAsync(string kullaniciId, string notId, CancellationToken ct = default);
    Task HepsiniSilAsync(string kullaniciId, CancellationToken ct = default);
}
