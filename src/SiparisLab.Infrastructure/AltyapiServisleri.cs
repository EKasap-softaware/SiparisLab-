using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;
using SiparisLab.Application.Yetki;
using SiparisLab.Infrastructure.Mesajlasma;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure;

public static class AltyapiServisleri
{
    // Api ve Web: veritabanı, olay kutusu ve giriş yapan kullanıcı. RabbitMQ'ya bağlanmazlar.
    public static IServiceCollection AltyapiEkle(this IServiceCollection servisler, string baglantiMetni)
    {
        servisler.AddDbContext<SiparisDbContext>(o => o.UseNpgsql(baglantiMetni));
        servisler.AddScoped<ISiparisYazici, EfSiparisRepository>();
        servisler.AddScoped<ISiparisOkuyucu, EfSiparisRepository>();
        servisler.AddScoped<IOlayKutusu, EfOlayKutusu>();

        // "Şu an kim giriş yapmış?" -> HttpContext'ten okunur. Scoped: her istek kendi kullanıcısını görür.
        servisler.AddHttpContextAccessor();
        servisler.AddScoped<IAktifKullanici, HttpAktifKullanici>();
        return servisler;
    }

    // Worker: outbox'ı RabbitMQ'ya gönderir ve gelen mesajları işler.
    public static IServiceCollection MesajIslemeEkle(
        this IServiceCollection servisler, string baglantiMetni, RabbitMqAyarlari rabbitMq)
    {
        servisler.AddDbContext<SiparisDbContext>(o => o.UseNpgsql(baglantiMetni));
        servisler.AddSingleton(rabbitMq);
        servisler.AddSingleton<ISiparisOlayYayinlayici, RabbitMqOlayYayinlayici>();
        servisler.AddScoped<OutboxGonderimi>();
        servisler.AddScoped<IIslenenMesajKaydi, EfIslenenMesajKaydi>();
        servisler.AddSingleton(new YenidenDenemeAyarlari());
        servisler.AddScoped<SiparisOlayIsleyicisi>();
        return servisler;
    }
}
