using SiparisLab.Domain;

namespace SiparisLab.Web.Models;

public record SiparisSatiriViewModel(
    Guid Id,
    string MusteriAdi,
    decimal Tutar,
    SiparisDurumu Durum,
    DateTime OlusturmaTarihi);
