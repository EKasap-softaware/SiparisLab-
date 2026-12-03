namespace SiparisLab.Application.Arayuzler;

// Uzun süreli hafıza: kullanıcının "hatırla" dediği notlar. Oturumlar arasında kalıcıdır.
// Application yalnızca bu arayüzü bilir; notların MongoDB'de durduğunu Infrastructure bilir.
public interface ISohbetHafizasi
{
    Task<IReadOnlyList<string>> NotlariGetirAsync(string kullaniciId, CancellationToken ct = default);

    Task NotEkleAsync(string kullaniciId, string not, CancellationToken ct = default);

    // Kullanıcının hem notlarını hem sohbet geçmişini siler.
    Task HepsiniSilAsync(string kullaniciId, CancellationToken ct = default);
}
