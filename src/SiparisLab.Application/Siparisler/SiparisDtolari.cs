using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Siparisler;

//RECORD : sadece veri taşımak için yazılmış, oluşturulduktan sonra değişmeyen ve içeriğine göre karşılaştırılan bir sınıf türüdür.
// Normal bir sınıfla satırlarca yazılacak şeyi tek satırda verir.
public record SiparisOlusturIstegi(decimal Tutar);

// Dışarıya verilen sipariş bilgisi. Domain nesnesi doğrudan dışarı çıkmaz.
public record SiparisDto(Guid Id, string MusteriAdi, decimal Tutar, SiparisDurumu Durum, DateTime OlusturmaTarihi)
{
    public static SiparisDto Siparisten(Siparis s)
        => new(s.Id, s.MusteriAdi, s.Tutar, s.Durum, s.OlusturmaTarihi);
}
