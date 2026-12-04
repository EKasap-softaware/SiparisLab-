using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Siparisler.Dtolar;

// Dışarıya verilen sipariş bilgisi. Domain nesnesi doğrudan dışarı çıkmaz.
public record SiparisDto(
    Guid Id,
    string MusteriAdi,
    decimal Tutar,
    SiparisDurumu Durum,
    DateTime OlusturmaTarihi)
{
    public static SiparisDto Siparisten(Siparis s)
        => new(s.Id, s.MusteriAdi, s.Tutar, s.Durum, s.OlusturmaTarihi);
}
