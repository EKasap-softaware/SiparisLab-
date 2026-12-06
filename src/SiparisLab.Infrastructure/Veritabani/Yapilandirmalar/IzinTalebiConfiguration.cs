using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Infrastructure.Veritabani.Yapilandirmalar;

public class IzinTalebiConfiguration : IEntityTypeConfiguration<IzinTalebi>
{
    public void Configure(EntityTypeBuilder<IzinTalebi> builder)
    {
        builder.ToTable("izin_talepleri");
        builder.HasKey(i => i.Id);
        builder.Ignore(i => i.Olaylar);
        builder.Ignore(i => i.GunSayisi);   // tarihlerden hesaplanır, saklanmaz
        builder.Property(i => i.PersonelAdi).IsRequired().HasMaxLength(Personel.AdSoyadEnFazla);
        builder.Property(i => i.Aciklama).IsRequired().HasMaxLength(IzinTalebi.AciklamaEnFazla);
        builder.Property(i => i.Durum).HasConversion<string>().HasMaxLength(20);

        builder.Property(i => i.KullaniciId).IsRequired().HasMaxLength(450);
        builder.HasIndex(i => i.KullaniciId);
        builder.HasOne<Personel>().WithMany().HasForeignKey(i => i.PersonelId).OnDelete(DeleteBehavior.Cascade);

        // İki yönetici aynı talebi aynı anda sonuçlandırırsa ikincisi 409 alır.
        builder.Property<uint>("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
