using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Bildirimler;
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

        // "Bildirimlerim" sorgusu MusteriId ile arayacağı için index.
        builder.Property(b => b.MusteriId).IsRequired().HasMaxLength(450);
        builder.HasIndex(b => b.MusteriId);

        // Her bildirim bir siparişe ait. Cascade: sipariş silinince bildirimleri de silinir.
        builder.HasOne<Siparis>()
            .WithMany()
            .HasForeignKey(b => b.SiparisId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
