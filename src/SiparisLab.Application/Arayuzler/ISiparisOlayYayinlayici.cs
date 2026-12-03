using SiparisLab.Application.Olaylar;

namespace SiparisLab.Application.Arayuzler;

public interface ISiparisOlayYayinlayici
{
    // mesajKimligi: aynı olay yeniden gönderilirse tüketici bu kimlikten tanır.
    // Dönüş ancak mesaj sunucu tarafından onaylandıktan sonra olur; aksi halde hata fırlatılır.
    Task YayinlaAsync(SiparisOlusturuldu olay, string mesajKimligi, CancellationToken ct = default);
}
