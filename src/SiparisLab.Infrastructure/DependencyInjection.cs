using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Interfaces;
using SiparisLab.Infrastructure.Bildirimler;
using SiparisLab.Infrastructure.Kimlik;
using SiparisLab.Infrastructure.Mesajlasma;
using SiparisLab.Infrastructure.Sohbet;
using SiparisLab.Infrastructure.Veritabani;
using SiparisLab.Infrastructure.Veritabani.Repositories;

namespace SiparisLab.Infrastructure;

// Application'daki arayüzlerin hangi sınıfla çalışacağı burada söylenir.
public static class DependencyInjection
{
    // Api ve Web: veritabanı ve giriş yapan kullanıcı. RabbitMQ'ya bağlanmazlar.
    public static IServiceCollection AltyapiEkle(this IServiceCollection servisler, string baglantiMetni)
    {
        VeritabaniEkle(servisler, baglantiMetni);
        servisler.AddHttpContextAccessor();
        servisler.AddScoped<IAktifKullanici, AktifKullanici>();
        servisler.AddScoped<ISiparisRepository, SiparisRepository>();
        servisler.AddScoped<IBildirimRepository, BildirimRepository>();
        servisler.AddScoped<IDepartmanRepository, DepartmanRepository>();
        servisler.AddScoped<IPersonelRepository, PersonelRepository>();
        servisler.AddScoped<IIzinRepository, IzinRepository>();
        servisler.AddScoped<IDenetimRepository, DenetimRepository>();
        servisler.AddScoped<IKullaniciHesaplari, KullaniciHesaplari>();   // UserManager'ı Api/Web kaydeder
        return servisler;
    }

    // Worker: veritabanı, RabbitMQ ve bildirim gönderimi.
    public static IServiceCollection MesajlasmaEkle(
        this IServiceCollection servisler, string baglantiMetni, RabbitMqAyarlari rabbitMq)
    {
        VeritabaniEkle(servisler, baglantiMetni);
        servisler.AddSingleton(rabbitMq);
        servisler.AddSingleton<RabbitMqOlayYayinlayici>();
        servisler.AddScoped<OutboxGonderimi>();
        servisler.AddScoped<MesajTemizligi>();
        servisler.AddScoped<IBildirimGonderici, SiteIciBildirimGonderici>();
        servisler.AddScoped<IIslenenMesajKaydi, IslenenMesajKaydi>();
        return servisler;
    }

    // Yalnızca Web: sohbet kutusunun Langflow ve MongoDB bağlantıları.
    public static IServiceCollection SohbetAltyapisiEkle(
        this IServiceCollection servisler, LangflowAyarlari langflow, MongoAyarlari mongo)
    {
        servisler.AddSingleton(langflow);
        servisler.AddSingleton(mongo);
        servisler.AddSingleton<ISohbetHafizasi, MongoSohbetHafizasi>();
        servisler.AddHttpClient<ISohbetAsistani, LangflowSohbetAsistani>()
            .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMinutes(2));
        return servisler;
    }

    private static void VeritabaniEkle(IServiceCollection servisler, string baglantiMetni)
    {
        servisler.AddDbContext<SiparisDbContext>(o => o.UseNpgsql(baglantiMetni));
        servisler.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<SiparisDbContext>());
    }
}
