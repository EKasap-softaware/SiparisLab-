using SiparisLab.Infrastructure.Mesajlasma;

namespace SiparisLab.Worker;

// Outbox'ı düzenli aralıkla boşaltır (yayıncı tarafı). Worker uygulaması açıkken arka planda sürekli çalışır.
// OutboxGonderimi ile birlikte çalışır: o, veritabanındaki bekleyen mesajları alır ve gönderir.
public class OutboxWorker : BackgroundService
{
    // Kaç saniyede bir outbox kontrol edilsin.
    private static readonly TimeSpan Aralik = TimeSpan.FromSeconds(2);

    private readonly IServiceScopeFactory _kapsamlar;
    private readonly ILogger<OutboxWorker> _log;

    // kapsamlar: her turda yeni bir "kapsam" açmak için (DbContext kapsamlıdır, uzun ömürlü kullanılamaz).
    // log: bilgi ve hata kayıtları.
    public OutboxWorker(IServiceScopeFactory kapsamlar, ILogger<OutboxWorker> log)
    {
        _kapsamlar = kapsamlar;
        _log = log;
    }

    // BackgroundService'in giriş noktası: uygulama açılınca başlar, kapanana kadar döner.
    // durdur: uygulama kapanırken iptal edilir, döngü o zaman biter.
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
