using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Departmanlar;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class DepartmanConfiguration : IEntityTypeConfiguration<Departman>
{
    public void Configure(EntityTypeBuilder<Departman> builder)
    {
        builder.ToTable("departmanlar");
        builder.HasKey(d => d.Id);
        builder.Ignore(d => d.Olaylar);
        builder.Property(d => d.Ad).IsRequired().HasMaxLength(Departman.AdEnFazla);
        builder.HasIndex(d => d.Ad).IsUnique();
    }
}
