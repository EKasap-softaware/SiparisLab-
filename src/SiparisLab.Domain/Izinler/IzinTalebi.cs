using SiparisLab.Domain.Izinler.Olaylar;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Domain.Izinler;

public class IzinTalebi : BaseEntity
{
    public const int AciklamaEnFazla = 500;

    private IzinTalebi()
    {
    }

    public IzinTalebi(Personel personel, DateOnly baslangic, DateOnly bitis, string? aciklama)
    {
        if (baslangic == default || bitis == default)
            throw new DomainHatasi("Başlangıç ve bitiş tarihi zorunlu.");
        if (bitis < baslangic)
            throw new DomainHatasi("Bitiş tarihi başlangıçtan önce olamaz.");
        if (aciklama?.Trim().Length > AciklamaEnFazla)
            throw new DomainHatasi($"Açıklama en fazla {AciklamaEnFazla} karakter olabilir.");

        Id = Guid.NewGuid();
        PersonelId = personel.Id;
        KullaniciId = personel.KullaniciId;
        PersonelAdi = personel.AdSoyad;
        Baslangic = baslangic;
        Bitis = bitis;
        Aciklama = aciklama?.Trim() ?? "";
        Durum = IzinDurumu.Bekliyor;
        OlusturmaTarihi = DateTime.UtcNow;
    }

    public Guid PersonelId { get; private set; }
    public string KullaniciId { get; private set; } = null!;   // talebin sahibi: listeleme ve bildirim için
    public string PersonelAdi { get; private set; } = null!;
    public DateOnly Baslangic { get; private set; }
    public DateOnly Bitis { get; private set; }               // bu gün de izne dahil
    public string Aciklama { get; private set; } = null!;
    public IzinDurumu Durum { get; private set; }
    public DateTime OlusturmaTarihi { get; private set; }

    public int GunSayisi => Bitis.DayNumber - Baslangic.DayNumber + 1;

    public void Onayla() => Sonuclandir(IzinDurumu.Onaylandi);

    public void Reddet() => Sonuclandir(IzinDurumu.Reddedildi);

    private void Sonuclandir(IzinDurumu yeni)
    {
        if (Durum != IzinDurumu.Bekliyor)
            throw new DomainHatasi("Sadece bekleyen izin talepleri onaylanabilir ya da reddedilebilir.");

        Durum = yeni;
        OlayEkle(new IzinSonuclandi(Id, KullaniciId, yeni == IzinDurumu.Onaylandi, Baslangic, Bitis));
    }
}
