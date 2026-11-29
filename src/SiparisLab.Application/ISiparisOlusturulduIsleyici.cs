using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Application
{
    public interface ISiparisOlusturulduIsleyici
    {
        Task IsleAsync(SiparisOlusturuldu olay , CancellationToken ct = default);
    }
}
