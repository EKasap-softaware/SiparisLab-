using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Application
{
    public record  SiparisOlusturuldu(Guid SiparisId, string MusteriAdi, decimal Tutar, DateTime OlusturmaTarihi);
    }
