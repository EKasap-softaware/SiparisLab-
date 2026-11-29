// src/SiparisLab.Application/ISiparisOlayYayinlayici.cs
namespace SiparisLab.Application;

public interface ISiparisOlayYayinlayici
{
    Task YayinlaAsync(SiparisOlusturuldu olay, CancellationToken ct = default);
}