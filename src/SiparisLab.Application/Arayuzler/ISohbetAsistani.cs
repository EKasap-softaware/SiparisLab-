namespace SiparisLab.Application.Arayuzler;

public interface ISohbetAsistani
{
    Task<string> SorAsync(string mesaj, string oturumId, CancellationToken ct = default);
}