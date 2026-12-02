using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SiparisLab.Domain;

namespace SiparisLab.Application

{
    public interface ISiparisYazici
    {Task EkleAsync(Siparis siparis, CancellationToken cancellationToken);
        Task KaydetAsync(CancellationToken ct = default);
        Task SilAsync(Siparis siparis, CancellationToken ct = default);
    }
}
