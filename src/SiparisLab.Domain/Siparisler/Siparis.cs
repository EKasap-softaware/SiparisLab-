using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Domain.Siparisler;

// Aggregate root: siparişle ilgili her değişiklik bu sınıfın metotlarından geçer.
public class Siparis : TemelVarlik
{
    private Siparis()
    {
    }
    // musteriId: siparişin sahibi olan kullanıcının kimliği. Domain kullanıcının nasıl giriş yaptığını
    // (Identity, cookie, JWT) bilmez; yalnızca "bu sipariş kimin" bilgisini tutar.
    public Siparis(string musteriId, string musteriAdi, decimal tutar)
    {
        if (string.IsNullOrWhiteSpace(musteriId))
            throw new DomainHatasi("Siparişin bir müşterisi olmalı.");
        if (string.IsNullOrWhiteSpace(musteriAdi))
            throw new DomainHatasi("Müşteri adı boş olamaz.");
        if (tutar <= 0)
            throw new DomainHatasi("Tutar sıfırdan büyük olmalı.");

        Id = Guid.NewGuid();
        MusteriId = musteriId;
        MusteriAdi = musteriAdi;
        Tutar = tutar;
        Durum = SiparisDurumu.Yeni;
        OlusturmaTarihi = DateTime.UtcNow;

        OlayEkle(new SiparisOlusturuldu(Id, MusteriAdi, Tutar, OlusturmaTarihi, MusteriId));
    }

    public string MusteriId { get; private set; } = null!;
    public string MusteriAdi { get; private set; } = null!;
    public decimal Tutar { get; private set; }
    public SiparisDurumu Durum { get; private set; }
    public DateTime OlusturmaTarihi { get; private set; }
    public void Ode()
    {
        if (Durum != SiparisDurumu.Yeni)
            throw new DomainHatasi("Sadece yeni siparişler ödenebilir.");
        Durum = SiparisDurumu.Odendi;
    }
    public void IptalEt()
    {
        if (Durum != SiparisDurumu.Yeni)
            throw new DomainHatasi("Sadece yeni siparişler iptal edilebilir.");
        Durum = SiparisDurumu.Iptal;
    }
    public bool SahibiMi(string? kullaniciId)
        => kullaniciId is not null && MusteriId == kullaniciId;

    // Silmenin kendisi altyapının işi; Domain yalnızca "silinebilir mi?" sorusunu yanıtlar.
    public void SilinmeyiDogrula()
    {
        // Sonuçlanmış (ödenmiş ya da iptal edilmiş) sipariş silinebilir; Yeni sipariş önce ödenmeli ya da iptal edilmeli.
        if (Durum == SiparisDurumu.Yeni)
            throw new DomainHatasi("Yeni siparişler silinemez. Önce ödeyin ya da iptal edin.");
    }

}
