namespace SiparisLab.Infrastructure.Kimlik;

// Tohum (seed) verisi: veritabanı ilk kurulduğunda hazır gelen roller ve admin hesabı.
// Değerler sabit olmalı; değişirse EF her migration'da "veri değişti" sanıp yeni UPDATE üretir.
// Şifre BURADA YOK: admin şifresi uygulama açılırken gizli ayardan (Admin:Sifre) verilir.
public static class KimlikTohumlari
{
    public const string AdminRolId = "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f01";
    public const string MusteriRolId = "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f02";
    public const string PersonelRolId = "7d6f4a8e-0c2b-4e5a-9f1d-3b8c2a6e1f03";

    public const string AdminId = "a0000000-0000-0000-0000-000000000001";
    public const string AdminEposta = "admin@siparislab.local";
    public const string AdminAdSoyad = "Yönetici";

    // Identity'nin iç alanları; tohumda sabit değer verilmezse her migration'da değişir.
    public const string AdminGuvenlikDamgasi = "3f2b9c1e-5a7d-4e8f-b6c0-d1e2f3a4b5c6";
    public const string AdminEszamanlilikDamgasi = "9e8d7c6b-5a4f-4e3d-8c2b-1a0f9e8d7c6b";
}
