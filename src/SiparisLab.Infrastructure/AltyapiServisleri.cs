using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;
using SiparisLab.Infrastructure.Mesajlasma;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure;

public static class AltyapiServisleri
{
    public static IServiceCollection AltyapiEkle(
        this IServiceCollection servisler, string baglantiMetni, RabbitMqAyarlari rabbitMq)
    {
        servisler.AddDbContext<SiparisDbContext>(o => o.UseNpgsql(baglantiMetni));
        servisler.AddSingleton(rabbitMq);
        servisler.AddScoped<ISiparisYazici, EfSiparisRepository>();
        servisler.AddScoped<ISiparisOkuyucu, EfSiparisRepository>();
        servisler.AddSingleton<ISiparisOlayYayinlayici, RabbitMqOlayYayinlayici>();

        // "Şu an kim giriş yapmış?" -> HttpContext'ten okunur. Scoped: her istek kendi kullanıcısını görür.
        servisler.AddHttpContextAccessor();
        servisler.AddScoped<IAktifKullanici, HttpAktifKullanici>();
        return servisler;
    }
}