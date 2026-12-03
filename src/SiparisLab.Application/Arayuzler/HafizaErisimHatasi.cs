namespace SiparisLab.Application.Arayuzler;

// Hafıza deposuna ulaşılamadığında fırlatılır. Böylece üst katmanlar MongoDB'nin hata türlerini tanımak zorunda kalmaz.
public class HafizaErisimHatasi : Exception
{
    public HafizaErisimHatasi(Exception ic) : base("Sohbet hafızasına ulaşılamadı.", ic)
    {
    }
}
