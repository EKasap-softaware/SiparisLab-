using SiparisLab.Application.Olaylar;

namespace SiparisLab.Application.Arayuzler;

public interface ISiparisOlayYayinlayici
{
    Task YayinlaAsync(SiparisOlusturuldu olay, CancellationToken ct = default);
}