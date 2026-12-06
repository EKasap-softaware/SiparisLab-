using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Bildirimler;
using SiparisLab.Application.Denetim;
using SiparisLab.Application.Departmanlar;
using SiparisLab.Application.Izinler;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Ozet;
using SiparisLab.Application.Personeller;
using SiparisLab.Application.Siparisler;
using SiparisLab.Application.Sohbet;

namespace SiparisLab.Application;

public static class DependencyInjection
{
    // Api ve Web.
    public static IServiceCollection UygulamaEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SiparisService>();
        servisler.AddScoped<DepartmanService>();
        servisler.AddScoped<PersonelService>();
        servisler.AddScoped<IzinService>();
        servisler.AddScoped<BildirimService>();
        servisler.AddScoped<OzetService>();
        servisler.AddScoped<DenetimService>();
        return servisler;
    }

    // Worker.
    public static IServiceCollection MesajIslemeEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<OlayBildirimService>();
        servisler.AddSingleton(new YenidenDenemeAyarlari());
        return servisler;
    }

    // Yalnızca Web: sağ alttaki sohbet kutusu.
    public static IServiceCollection SohbetEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SohbetService>();
        return servisler;
    }
}
