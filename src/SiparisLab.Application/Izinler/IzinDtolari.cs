using SiparisLab.Domain.Izinler;

namespace SiparisLab.Application.Izinler;

public record IzinTalebiIstegi(DateOnly Baslangic, DateOnly Bitis, string? Aciklama);

public record IzinDto(
    Guid Id, string PersonelAdi, DateOnly Baslangic, DateOnly Bitis, int GunSayisi, string Aciklama, IzinDurumu Durum)
{
    public static IzinDto Izinden(IzinTalebi i)
        => new(i.Id, i.PersonelAdi, i.Baslangic, i.Bitis, i.GunSayisi, i.Aciklama, i.Durum);
}
