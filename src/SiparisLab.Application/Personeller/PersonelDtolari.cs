namespace SiparisLab.Application.Personeller;

public record PersonelOlusturIstegi(
    string AdSoyad, string Eposta, string Sifre, Guid DepartmanId, string Unvan, DateOnly IseGirisTarihi);

public record PersonelDto(Guid Id, string AdSoyad, string Departman, string Unvan, DateOnly IseGirisTarihi);
