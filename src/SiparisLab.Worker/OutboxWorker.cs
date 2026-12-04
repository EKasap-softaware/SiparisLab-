using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

// Outbox'ı düzenli aralıkla boşaltır.
// OutboxGonderimi ile birlikte çalışır: o, veritabanındaki bekleyen mesajları alır ve gönderir.
public class OutboxWorker : BackgroundService
{
    private static readonly TimeSpan Aralik = TimeSpan.FromSeconds(2);

    private readonly IServiceScopeFactory _kapsamlar;
    private readonly ILogger<OutboxWorker> _log;

    public OutboxWorker(IServiceScopeFactory kapsamlar, ILogger<OutboxWorker> log)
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
                // DbContext scoped: her tur kendi kapsamını açar.
                using var kapsam = _kapsamlar.CreateScope();
                var sayi = await kapsam.ServiceProvider.GetRequiredService<OutboxGonderimi>().BekleyenleriGonderAsync(durdur);
                if (sayi > 0)
                    _log.LogInformation("Outbox: {Sayi} olay gönderildi.", sayi);
            }
            catch (Exception hata) when (hata is not OperationCanceledException)
            {
                // Veritabanı geçici olarak yoksa servis ölmesin.
                _log.LogError(hata, "Outbox okunamadı.");
            }
        }
        while (await zamanlayici.WaitForNextTickAsync(durdur));
    }
}
