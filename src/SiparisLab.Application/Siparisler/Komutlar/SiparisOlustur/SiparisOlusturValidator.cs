using SiparisLab.Domain.Ortak;

namespace SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;

// Komut işlenmeden önce girdiyi kontrol eder. Aynı kural Domain'de de durur: Siparis geçersiz oluşamaz.
public class SiparisOlusturValidator
{
    public void Dogrula(SiparisOlusturKomutu komut)
    {
        if (komut.Tutar <= 0)
            throw new DomainHatasi("Tutar sıfırdan büyük olmalı.");
    }
}
