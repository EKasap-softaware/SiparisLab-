using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Personeller;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class PersonelConfiguration : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.ToTable("personeller");
        builder.HasKey(p => p.Id);
        builder.Ignore(p => p.Olaylar);
        builder.Property(p => p.AdSoyad).IsRequired().HasMaxLength(Personel.AdSoyadEnFazla);
        builder.Property(p => p.Unvan).IsRequired().HasMaxLength(Personel.UnvanEnFazla);

        // Bir kullanıcı hesabının en fazla bir personel kaydı olur.
        builder.Property(p => p.KullaniciId).IsRequired().HasMaxLength(450);
        builder.HasIndex(p => p.KullaniciId).IsUnique();

        // Restrict: personeli olan hesap ya da departman silinemez.
        builder.HasOne<Kullanici>().WithMany().HasForeignKey(p => p.KullaniciId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Departman>().WithMany().HasForeignKey(p => p.DepartmanId).OnDelete(DeleteBehavior.Restrict);
    }
}
