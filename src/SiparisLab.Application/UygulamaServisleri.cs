// src/SiparisLab.Application/UygulamaServisleri.cs
using Microsoft.Extensions.DependencyInjection;

namespace SiparisLab.Application;

public static class UygulamaServisleri
{
    public static IServiceCollection UygulamaEkle(this IServiceCollection servisler)
    {
        servisler.AddScoped<SiparisServisi>();
        servisler.AddScoped<SiparisOdemeServisi>();
        servisler.AddScoped<SiparisIptalServisi>();
        servisler.AddScoped<SiparisSilmeServisi>();
        servisler.AddScoped<SiparisSorguServisi>();
        return servisler;
    }
}