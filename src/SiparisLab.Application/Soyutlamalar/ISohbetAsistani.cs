namespace SiparisLab.Application.Soyutlamalar;

public interface ISohbetAsistani
{
    // bilgi: cevapta kullanılacak ek bağlam (sipariş özeti, notlar).
    Task<string> SorAsync(string mesaj, string oturumId, string? bilgi = null, CancellationToken ct = default);
}
