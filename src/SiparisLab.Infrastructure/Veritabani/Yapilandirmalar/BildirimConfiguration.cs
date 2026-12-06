using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class BildirimConfiguration : IEntityTypeConfiguration<Bildirim>
{
    public void Configure(EntityTypeBuilder<Bildirim> builder)
    {
        builder.ToTable("bildirimler");
        builder.HasKey(b => b.Id);
        builder.Ignore(b => b.Olaylar);
        builder.Property(b => b.Metin).IsRequired().HasMaxLength(500);

        // "Bildirimlerim" sorgusu AliciId ile arayacağı için index.
        builder.Property(b => b.AliciId).IsRequired().HasMaxLength(450);
        builder.HasIndex(b => b.AliciId);

        // Bildirimin konusu ya sipariş ya izin talebi. Cascade: konu silinince bildirimi de silinir.
        builder.HasOne<Siparis>()
            .WithMany()
            .HasForeignKey(b => b.SiparisId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<IzinTalebi>()
            .WithMany()
            .HasForeignKey(b => b.IzinTalebiId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
