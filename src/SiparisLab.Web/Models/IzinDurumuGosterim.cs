using SiparisLab.Domain.Izinler;

namespace SiparisLab.Web.Models;

public static class IzinDurumuGosterim
{
    public static string Gorunen(this IzinDurumu durum) => durum switch
    {
        IzinDurumu.Bekliyor => "Bekliyor",
        IzinDurumu.Onaylandi => "Onaylandı",
        IzinDurumu.Reddedildi => "Reddedildi",
        _ => durum.ToString()
    };

    public static string RozetSinifi(this IzinDurumu durum) => durum switch
    {
        IzinDurumu.Bekliyor => "bg-warning text-dark",
        IzinDurumu.Onaylandi => "bg-success",
        IzinDurumu.Reddedildi => "bg-danger",
        _ => "bg-light text-dark"
    };
}
