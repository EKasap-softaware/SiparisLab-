using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Denetim;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class DenetimKaydiConfiguration : IEntityTypeConfiguration<DenetimKaydi>
{
    public void Configure(EntityTypeBuilder<DenetimKaydi> builder)
    {
        builder.ToTable("denetim_kayitlari");
        builder.HasKey(k => k.Id);
        builder.Property(k => k.KullaniciId).HasMaxLength(450);
        builder.Property(k => k.KullaniciAdi).IsRequired().HasMaxLength(200);
        builder.Property(k => k.Islem).IsRequired().HasMaxLength(30);
        builder.Property(k => k.Varlik).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Ozet).IsRequired().HasMaxLength(DenetimKaydi.OzetEnFazla);
        builder.HasIndex(k => k.Tarih);   // liste hep tarihe göre sıralı
    }
}
