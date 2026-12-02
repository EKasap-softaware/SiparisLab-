using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Application.Arayuzler;

namespace SiparisLab.Infrastructure.Sohbet;

public static class SohbetServisleri
{
    public static IServiceCollection SohbetEkle(this IServiceCollection servisler, LangflowAyarlari ayarlar)
    {
        servisler.AddSingleton(ayarlar);
        servisler.AddHttpClient<ISohbetAsistani, LangflowSohbetAsistani>()
            .ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMinutes(2));
        return servisler;
    }
}
