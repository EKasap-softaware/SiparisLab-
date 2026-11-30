using SiparisLab.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Worker
{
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
}
