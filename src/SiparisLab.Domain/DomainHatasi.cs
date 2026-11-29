using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Domain
{
    public class DomainHatasi:Exception
    {
        public DomainHatasi(string mesaj):base(mesaj)
        { 
            
        }
    }
}
