using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;

namespace SiparisLab.Infrastructure.Sohbet;

public static class SohbetServisleri
{
    public static IServiceCollection SohbetEkle(this IServiceCollection servisler, LangflowAyarlari langflow, MongoAyarlari mongo)
    {
        servisler.AddSingleton(langflow);
        servisler.AddSingleton(mongo);
        servisler.AddSingleton<ISohbetHafizasi, MongoSohbetHafizasi>();
        // UygulamaEkle'de değil burada: Api sohbet asistanını kaydetmez, orada çözülemezdi.
        servisler.AddScoped<SiparisliSohbetServisi>();
        servisler.AddHttpClient<LangflowSohbetAsistani>()
            .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMinutes(2));
        // ISohbetAsistani isteyen, hafıza katmanını alır; o da içeride Langflow istemcisini çağırır.
        servisler.AddScoped<ISohbetAsistani>(sp => new HafizaliSohbetAsistani(
            sp.GetRequiredService<LangflowSohbetAsistani>(),
            sp.GetRequiredService<ISohbetHafizasi>()));
        return servisler;
    }
}
