namespace SiparisLab.Domain.Ortak;

// Rol adları tek yerde: [Authorize(Roles = Roller.Admin)], User.IsInRole(...) ve tohum verisi aynı metni kullanır.
public static class Roller
{
    public const string Admin = "Admin";
    public const string Personel = "Personel";
    public const string Musteri = "Musteri";
}
