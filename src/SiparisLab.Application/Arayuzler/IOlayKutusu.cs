using SiparisLab.Application.Olaylar;

namespace SiparisLab.Application.Arayuzler;

// Outbox: olay hemen gönderilmez, bir sonraki kayıt işlemiyle birlikte veritabanına yazılır.
// Ekle bilerek senkron ve kayıtsızdır; siparişi kaydeden işlem olayı da kaydeder (ya ikisi ya hiçbiri).
public interface IOlayKutusu
{
    void Ekle(SiparisOlusturuldu olay);
}
