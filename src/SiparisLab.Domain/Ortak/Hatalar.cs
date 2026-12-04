namespace SiparisLab.Domain.Ortak;

// İş kuralı bozuldu (Api'de 400).
public class DomainHatasi : Exception
{
    public DomainHatasi(string mesaj) : base(mesaj)
    {
    }
}

// Kim olduğu belli ama bu işe yetkisi yok (Api'de 403).
public class YetkiHatasi : Exception
{
    public YetkiHatasi(string mesaj) : base(mesaj)
    {
    }
}

// Sohbet hafızasına (MongoDB) ulaşılamadı.
public class HafizaErisimHatasi : Exception
{
    public HafizaErisimHatasi(Exception ic) : base("Sohbet hafızasına ulaşılamadı.", ic)
    {
    }
}
