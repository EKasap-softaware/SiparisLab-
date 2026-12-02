namespace SiparisLab.Application.Yetki;

// Rol adları tek yerde: [Authorize(Roles = Roller.Admin)], User.IsInRole(...) ve tohum verisi aynı metni kullanır.
public static class Roller
{
    public const string Admin = "Admin";
    public const string Musteri = "Musteri";
}
