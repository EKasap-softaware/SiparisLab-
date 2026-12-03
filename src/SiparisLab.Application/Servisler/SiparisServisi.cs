using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;

namespace SiparisLab.Application.Servisler;

public class SiparisServisi
{
    private readonly ISiparisYazici _yazici;
    private readonly IOlayKutusu _olayKutusu;
    private readonly IAktifKullanici _kullanici;

    public SiparisServisi(ISiparisYazici yazici, IOlayKutusu olayKutusu, IAktifKullanici kullanici)
    {
        _yazici = yazici;
        _olayKutusu = olayKutusu;
        _kullanici = kullanici;
    }

    // Sipariş her zaman giriş yapan kişi adına açılır; müşteri adı formdan değil hesaptan gelir.
    // Böylece kimse başkası adına sipariş açamaz.
    public async Task<Siparis> SiparisOlusturAsync(decimal tutar, CancellationToken ct = default)
    {
        var musteriId = _kullanici.GirisYapmisId();
        var siparis = new Siparis(musteriId, _kullanici.AdSoyad ?? "", tutar);

        // Olay önce kutuya konur; EkleAsync'in tek SaveChanges'i siparişi ve olayı birlikte yazar.
        // RabbitMQ kapalı olsa bile olay kaybolmaz: Worker sonra gönderir.
        _olayKutusu.Ekle(new SiparisOlusturuldu(siparis.Id, siparis.MusteriAdi, siparis.Tutar, siparis.OlusturmaTarihi));
        await _yazici.EkleAsync(siparis, ct);

        return siparis;
    }
}
