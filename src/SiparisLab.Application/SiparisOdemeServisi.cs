using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Application
{
    public class SiparisOdemeServisi
    {
        private readonly ISiparisOkuyucu _okuyucu;
        private readonly ISiparisYazici _yazici;

        public SiparisOdemeServisi(ISiparisOkuyucu okuyucu, ISiparisYazici yazici)
        {
            _okuyucu = okuyucu;
            _yazici = yazici;
        }
        
        public async Task<bool> OdeAsync(Guid siparisId, CancellationToken ct)
        {
            var siparis = await _okuyucu.IdIleGetirAsync(siparisId, ct);
            if (siparis == null)
            {
                return false;
            }

            siparis.Ode();
            await _yazici.KaydetAsync(CancellationToken.None);
            return true;
        }
    }
}
