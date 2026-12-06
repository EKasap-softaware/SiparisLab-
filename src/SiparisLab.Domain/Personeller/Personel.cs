using SiparisLab.Domain.Ortak;

namespace SiparisLab.Domain.Personeller;

// Şirket çalışanı. Giriş bilgileri (e-posta, şifre) kullanıcı hesabında, işe ait bilgiler burada durur.
public class Personel : BaseEntity
{
    public const int AdSoyadEnFazla = 200;
    public const int UnvanEnFazla = 100;

    private Personel()
    {
    }

    public Personel(string kullaniciId, string adSoyad, Guid departmanId, string unvan, DateOnly iseGirisTarihi)
    {
        if (string.IsNullOrWhiteSpace(kullaniciId))
            throw new DomainHatasi("Personelin bir kullanıcı hesabı olmalı.");
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new DomainHatasi("Ad soyad boş olamaz.");
        if (adSoyad.Trim().Length > AdSoyadEnFazla)
            throw new DomainHatasi($"Ad soyad en fazla {AdSoyadEnFazla} karakter olabilir.");
        if (departmanId == Guid.Empty)
            throw new DomainHatasi("Personelin bir departmanı olmalı.");
        if (string.IsNullOrWhiteSpace(unvan))
            throw new DomainHatasi("Unvan boş olamaz.");
        if (unvan.Trim().Length > UnvanEnFazla)
            throw new DomainHatasi($"Unvan en fazla {UnvanEnFazla} karakter olabilir.");
        if (iseGirisTarihi == default)
            throw new DomainHatasi("İşe giriş tarihi zorunlu.");

        Id = Guid.NewGuid();
        KullaniciId = kullaniciId;
        AdSoyad = adSoyad.Trim();
        DepartmanId = departmanId;
        Unvan = unvan.Trim();
        IseGirisTarihi = iseGirisTarihi;
    }

    public string KullaniciId { get; private set; } = null!;
    public string AdSoyad { get; private set; } = null!;
    public Guid DepartmanId { get; private set; }
    public string Unvan { get; private set; } = null!;
    public DateOnly IseGirisTarihi { get; private set; }
}
