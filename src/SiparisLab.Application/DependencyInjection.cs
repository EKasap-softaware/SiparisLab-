using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Bildirimler.OlayIsleyiciler;
using SiparisLab.Application.Bildirimler.Sorgular.BildirimleriListele;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Komutlar.SiparisIptalEt;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOde;
using SiparisLab.Application.Siparisler.Komutlar.SiparisOlustur;
using SiparisLab.Application.Siparisler.Komutlar.SiparisSil;
using SiparisLab.Application.Siparisler.Sorgular.SiparisGetir;
using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
using SiparisLab.Application.Sohbet;

namespace SiparisLab.Application;

public static class DependencyInjection
{
    // Api ve Web.
    public static IServiceCollection UygulamaEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SiparisOlusturValidator>();
        servisler.AddScoped<SiparisOlusturHandler>();
        servisler.AddScoped<SiparisOdeHandler>();
        servisler.AddScoped<SiparisIptalEtHandler>();
        servisler.AddScoped<SiparisSilHandler>();
        servisler.AddScoped<SiparisGetirHandler>();
        servisler.AddScoped<SiparisleriListeleHandler>();
        servisler.AddScoped<SiparisSayfasiGetirHandler>();
        servisler.AddScoped<BildirimleriListeleHandler>();
        return servisler;
    }

    // Worker.
    public static IServiceCollection MesajIslemeEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SiparisOnayBildirimiHandler>();
        servisler.AddSingleton(new YenidenDenemeAyarlari());
        return servisler;
    }

    // Yalnızca Web: sağ alttaki sohbet kutusu.
    public static IServiceCollection SohbetEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SohbetServisi>();
        return servisler;
    }
}
