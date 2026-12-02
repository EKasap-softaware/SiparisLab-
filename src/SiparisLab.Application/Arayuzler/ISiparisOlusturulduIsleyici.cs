using SiparisLab.Application.Olaylar;

namespace SiparisLab.Application.Arayuzler;

public interface ISiparisOlusturulduIsleyici
{
    Task IsleAsync(SiparisOlusturuldu olay , CancellationToken ct = default);
}
