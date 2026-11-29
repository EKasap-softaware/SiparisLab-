using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SiparisLab.Infrastructure
{
    public class RabbitMqAyarlari
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 5672;
        public string KulalniciAdi { get; set; } = "guset";
        public string Sifre { get; set; } = "<SILINDI>";
        public string Kuyruk { get; set; } = "siparis-olaylari";
    }
}
