// src/SiparisLab.Infrastructure/SiparisConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure;

public class SiparisConfiguration : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("siparisler");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.MusteriAdi).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Tutar).HasPrecision(18, 2);
        builder.Property(s => s.Durum).HasConversion<string>().HasMaxLength(20);

        // Eşzamanlılık belirteci: PostgreSQL'in xmin sistem sütunu satır her güncellendiğinde değişir.
        // İki istek aynı siparişi aynı anda değiştirirse ikincisi DbUpdateConcurrencyException alır.
        builder.Property<uint>("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}