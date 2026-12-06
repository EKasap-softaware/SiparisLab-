using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class OutboxMesajiConfiguration : IEntityTypeConfiguration<OutboxMesaji>
{
    public void Configure(EntityTypeBuilder<OutboxMesaji> builder)
    {
        builder.ToTable("outbox_mesajlari");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Tur).HasMaxLength(100);
        builder.Property(m => m.Icerik).IsRequired();
        builder.Property(m => m.SonHata).HasMaxLength(500);
        // Gönderici sürekli "gönderilmemiş olanlar, eskiden yeniye" diye sorar.
        builder.HasIndex(m => new { m.GonderilmeTarihi, m.OlusturmaTarihi });
    }
}

public class IslenenMesajConfiguration : IEntityTypeConfiguration<IslenenMesaj>
{
    public void Configure(EntityTypeBuilder<IslenenMesaj> builder)
    {
        builder.ToTable("islenen_mesajlar");
        // Birincil anahtar aynı işin iki kez kaydedilmesini veritabanı düzeyinde de engeller.
        builder.HasKey(m => m.Anahtar);
        builder.Property(m => m.Anahtar).HasMaxLength(200);
    }
}
