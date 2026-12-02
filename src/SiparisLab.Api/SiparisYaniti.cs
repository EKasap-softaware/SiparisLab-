// src/SiparisLab.Api/SiparisYaniti.cs
using SiparisLab.Domain;

namespace SiparisLab.Api;

// Api'nin dışarıya verdiği sözleşme (response DTO). Domain nesnesi (Siparis) doğrudan JSON'a çevrilmez:
// Domain'e yeni bir alan eklendiğinde istemcilere istemeden sızmasın, Api sözleşmesi Domain'den bağımsız değişebilsin.
public record SiparisYaniti(
    Guid Id,
    string MusteriAdi,
    decimal Tutar,
    SiparisDurumu Durum,
    DateTime OlusturmaTarihi)
{
    public static SiparisYaniti Siparisten(Siparis s)
        => new(s.Id, s.MusteriAdi, s.Tutar, s.Durum, s.OlusturmaTarihi);
}
