using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class SiparisConfiguration : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("siparisler");
        builder.HasKey(s => s.Id);
        builder.Ignore(s => s.Olaylar);
        builder.Property(s => s.MusteriAdi).IsRequired().HasMaxLength(200);
        builder.Property(s => s.Tutar).HasPrecision(18, 2);
        builder.Property(s => s.Durum).HasConversion<string>().HasMaxLength(20);

        // Sahiplik: her sipariş bir kullanıcıya ait. FK veritabanı düzeyinde "olmayan kullanıcıya sipariş" yazılmasını engeller.
        // Restrict: siparişi olan kullanıcı silinemez (sipariş geçmişi kaybolmasın).
        // Index: "müşterinin siparişleri" sorgusu (WHERE MusteriId = ...) her listede çalışıyor, hızlı olmalı.
        builder.Property(s => s.MusteriId).IsRequired().HasMaxLength(450);
        builder.HasIndex(s => s.MusteriId);
        builder.HasOne<Kullanici>()
            .WithMany()
            .HasForeignKey(s => s.MusteriId)
            .OnDelete(DeleteBehavior.Restrict);

        // Eşzamanlılık belirteci: PostgreSQL'in xmin sistem sütunu satır her güncellendiğinde değişir.
        // İki istek aynı siparişi aynı anda değiştirirse ikincisi DbUpdateConcurrencyException alır.
        builder.Property<uint>("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
