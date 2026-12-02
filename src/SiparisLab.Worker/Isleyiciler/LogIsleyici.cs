using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;

namespace SiparisLab.Worker.Isleyiciler;

public  class LogIsleyici : ISiparisOlusturulduIsleyici
{
    private readonly ILogger<LogIsleyici> _log;
    public LogIsleyici(ILogger<LogIsleyici> log)
    {
        _log = log;
    }
    public Task IsleAsync(SiparisOlusturuldu olay , CancellationToken ct = default)
    {
        _log.LogInformation("Sipariş Oluşturuldu: {SiparisId}, Müşteri: {MusteriAdi}, Tutar: {Tutar}, Tarih: {OlusturmaTarihi}",
            olay.SiparisId, olay.MusteriAdi, olay.Tutar, olay.OlusturmaTarihi);
        return Task.CompletedTask;
    }

}
