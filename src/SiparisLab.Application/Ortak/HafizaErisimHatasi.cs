namespace SiparisLab.Application.Ortak;

// Sohbet hafızasına (MongoDB) ulaşılamadı. İş kuralı değil, dış sistem hatası: bu yüzden Domain'de değil.
public class HafizaErisimHatasi : Exception
{
    public HafizaErisimHatasi(Exception ic) : base("Sohbet hafızasına ulaşılamadı.", ic)
    {
    }
}
