using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Interfaces;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Denetim;
using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Infrastructure.Veritabani;

// IdentityDbContext: kullanıcı, rol, kullanıcı-rol vb. tabloları (AspNetUsers, AspNetRoles...) hazır getirir.
// Siparişlerle aynı veritabanında: sipariş -> kullanıcı yabancı anahtarı (FK) kurulabilsin diye.
public class SiparisDbContext : IdentityDbContext<Kullanici>, IUnitOfWork
{
    private readonly IAktifKullanici? _kullanici;

    // kullanici: denetim kaydına "kim yaptı" yazılır. Worker'da giriş yapan kimse yoktur (null), kayıt "Sistem" adıyla tutulur.
    public SiparisDbContext(DbContextOptions<SiparisDbContext> options, IAktifKullanici? kullanici = null) : base(options)
    {
        _kullanici = kullanici;
    }

    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();
    public DbSet<Departman> Departmanlar => Set<Departman>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<IzinTalebi> IzinTalepleri => Set<IzinTalebi>();
    public DbSet<DenetimKaydi> DenetimKayitlari => Set<DenetimKaydi>();
    public DbSet<OutboxMesaji> OutboxMesajlari => Set<OutboxMesaji>();
    public DbSet<IslenenMesaj> IslenenMesajlar => Set<IslenenMesaj>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        DenetimiYaz();
        OlaylariOutboxaYaz();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        DenetimiYaz();
        OlaylariOutboxaYaz();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    }

    // Denetlenen varlıklarda her ekleme, değişiklik ve silme, verinin kendisiyle aynı kayıtta denetim tablosuna yazılır.
    // Servislerin hiçbirinin bunu bilmesi gerekmez: yeni bir işlem eklenince de otomatik denetlenir.
    private static readonly HashSet<Type> Denetlenenler = [typeof(Siparis), typeof(Departman), typeof(Personel), typeof(IzinTalebi)];

    private void DenetimiYaz()
    {
        var degisenler = ChangeTracker.Entries()
            .Where(e => e.Entity is BaseEntity && Denetlenenler.Contains(e.Entity.GetType())
                        && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .ToList();

        foreach (var giris in degisenler)
        {
            var (islem, ozet) = giris.State switch
            {
                EntityState.Added => ("Oluşturuldu", ""),
                EntityState.Deleted => ("Silindi", ""),
                _ => ("Değişti", DegisenAlanlar(giris))
            };
            if (islem == "Değişti" && ozet.Length == 0)
                continue;   // yalnızca teknik alan (eşzamanlılık belirteci) değişmiş

            DenetimKayitlari.Add(new DenetimKaydi(
                _kullanici?.Id, _kullanici?.AdSoyad ?? "Sistem", islem,
                giris.Entity.GetType().Name, ((BaseEntity)giris.Entity).Id, ozet));
        }
    }

    // "Durum: Yeni → Odendi". Kimlik ve teknik alanlar (xmin) yazılmaz.
    private static string DegisenAlanlar(Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry giris)
        => string.Join("; ", giris.Properties
            .Where(p => p.IsModified && !p.Metadata.IsShadowProperty() && !p.Metadata.IsConcurrencyToken && !p.Metadata.IsPrimaryKey())
            .Select(p => $"{p.Metadata.Name}: {p.OriginalValue} → {p.CurrentValue}"));

    // Varlıkların ürettiği olaylar, verinin kendisiyle aynı kayıtta outbox tablosuna yazılır.
    // Mesaj hemen gönderilmez: RabbitMQ kapalı olsa bile kaybolmaz, Worker sonra gönderir.
    private void OlaylariOutboxaYaz()
    {
        var varliklar = ChangeTracker.Entries<BaseEntity>().Select(e => e.Entity).ToList();
        foreach (var varlik in varliklar)
        {
            foreach (var olay in varlik.Olaylar)
                OutboxMesajlari.Add(OutboxMesaji.Olustur(olay));
            varlik.OlaylariTemizle();
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // önce Identity tabloları; atlanırsa anahtarlar tanımsız kalır
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiparisDbContext).Assembly);
    }
}
