using SiparisLab.Domain;

namespace SiparisLab.Application.Arayuzler;


public interface ISiparisYazici
{
    Task EkleAsync(Siparis siparis, CancellationToken cancellationToken);
    Task KaydetAsync(CancellationToken ct = default);
    Task SilAsync(Siparis siparis, CancellationToken ct = default);
}
