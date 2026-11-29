using SiparisLab.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Worker
{
    public class EpostaIsleyici : ISiparisOlusturulduIsleyici
    {
        private readonly ILogger<EpostaIsleyici> log;
        public EpostaIsleyici(ILogger<EpostaIsleyici> log)
        {
            this.log = log;
        }
        public Task IsleAsync(SiparisOlusturuldu olusturldu, CancellationToken ct = default)
        {
            log.LogInformation("Sipariş oluşturuldu: {SiparisId}, Müşteri: {MusteriAdi}, Tutar: {Tutar}, Tarih: {OlusturmaTarihi}",
                olusturldu.SiparisId, olusturldu.MusteriAdi, olusturldu.Tutar, olusturldu.OlusturmaTarihi);
            // Burada e-posta gönderme işlemi yapılabilir.
            return Task.CompletedTask;
        }
    }
}
