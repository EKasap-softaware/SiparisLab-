using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;

namespace SiparisLab.Infrastructure.Sohbet;

public static class SohbetServisleri
{
    public static IServiceCollection SohbetEkle(this IServiceCollection servisler, LangflowAyarlari ayarlar)
    {
        servisler.AddSingleton(ayarlar);
        // UygulamaEkle'de değil burada: Api sohbet asistanını kaydetmez, orada çözülemezdi.
        servisler.AddScoped<SiparisliSohbetServisi>();
        servisler.AddHttpClient<ISohbetAsistani, LangflowSohbetAsistani>()
            .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMinutes(2));
        return servisler;
    }
}
