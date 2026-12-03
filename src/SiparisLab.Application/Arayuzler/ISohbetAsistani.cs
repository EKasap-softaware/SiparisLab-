namespace SiparisLab.Application.Arayuzler;

public interface ISohbetAsistani
{
    // bilgi: asistanın cevap verirken kullanacağı ek bağlam (ör. sipariş özeti). Sohbet geçmişine yazılmaz.
    Task<string> SorAsync(string mesaj, string oturumId, string? bilgi = null, CancellationToken ct = default);
}
