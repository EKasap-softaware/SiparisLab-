using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

// Günde bir kez (ve açılışta) eski mesaj kayıtlarını temizler.
public class TemizlikWorker : BackgroundService
{
    private static readonly TimeSpan Aralik = TimeSpan.FromDays(1);

    private readonly IServiceScopeFactory _kapsamlar;
    private readonly ILogger<TemizlikWorker> _log;

    public TemizlikWorker(IServiceScopeFactory kapsamlar, ILogger<TemizlikWorker> log)
    {
        _kapsamlar = kapsamlar;
        _log = log;
    }

    protected override async Task ExecuteAsync(CancellationToken durdur)
    {
        using var zamanlayici = new PeriodicTimer(Aralik);
        do
        {
            try
            {
                using var kapsam = _kapsamlar.CreateScope();
                var sayi = await kapsam.ServiceProvider.GetRequiredService<MesajTemizligi>().EskileriSilAsync(durdur);
                if (sayi > 0)
                    _log.LogInformation("Temizlik: {Sayi} eski mesaj kaydı silindi.", sayi);
            }
            catch (Exception hata) when (hata is not OperationCanceledException)
            {
                _log.LogError(hata, "Eski mesaj kayıtları silinemedi.");
            }
        }
        while (await zamanlayici.WaitForNextTickAsync(durdur));
    }
}
