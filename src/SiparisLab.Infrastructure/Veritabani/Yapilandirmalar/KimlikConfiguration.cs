using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Ortak;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

// Kullanıcı tablosunun ek alanı ve tohum verisi. HasData ile verilen satırları migration INSERT eder.
public class KullaniciConfiguration : IEntityTypeConfiguration<Kullanici>
{
    public void Configure(EntityTypeBuilder<Kullanici> builder)
    {
        builder.Property(k => k.AdSoyad).IsRequired().HasMaxLength(200);

        builder.HasData(new Kullanici
        {
            Id = KimlikTohumlari.AdminId,
            UserName = KimlikTohumlari.AdminEposta,             // giriş e-postayla yapılır
            NormalizedUserName = KimlikTohumlari.AdminEposta.ToUpperInvariant(),
            Email = KimlikTohumlari.AdminEposta,
            NormalizedEmail = KimlikTohumlari.AdminEposta.ToUpperInvariant(),
            EmailConfirmed = true,
            AdSoyad = KimlikTohumlari.AdminAdSoyad,
            LockoutEnabled = true,
            SecurityStamp = KimlikTohumlari.AdminGuvenlikDamgasi,
            ConcurrencyStamp = KimlikTohumlari.AdminEszamanlilikDamgasi,
            PasswordHash = null                                  // KimlikTohumlayici açılışta verir
        });
    }
}

public class RolConfiguration : IEntityTypeConfiguration<IdentityRole>
{
    public void Configure(EntityTypeBuilder<IdentityRole> builder)
    {
        builder.HasData(
            new IdentityRole
            {
                Id = KimlikTohumlari.AdminRolId,
                Name = Roller.Admin,
                NormalizedName = Roller.Admin.ToUpperInvariant(),
                ConcurrencyStamp = KimlikTohumlari.AdminRolId
            },
            new IdentityRole
            {
                Id = KimlikTohumlari.MusteriRolId,
                Name = Roller.Musteri,
                NormalizedName = Roller.Musteri.ToUpperInvariant(),
                ConcurrencyStamp = KimlikTohumlari.MusteriRolId
            },
            new IdentityRole
            {
                Id = KimlikTohumlari.PersonelRolId,
                Name = Roller.Personel,
                NormalizedName = Roller.Personel.ToUpperInvariant(),
                ConcurrencyStamp = KimlikTohumlari.PersonelRolId
            });
    }
}

public class KullaniciRolConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
{
    public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
    {
        builder.HasData(new IdentityUserRole<string>
        {
            UserId = KimlikTohumlari.AdminId,
            RoleId = KimlikTohumlari.AdminRolId
        });
    }
}
