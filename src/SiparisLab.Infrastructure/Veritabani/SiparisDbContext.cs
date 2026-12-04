using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Bildirimler;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Domain.Siparisler.Olaylar;

namespace SiparisLab.Infrastructure.Veritabani;

// IdentityDbContext: kullanıcı, rol, kullanıcı-rol vb. tabloları (AspNetUsers, AspNetRoles...) hazır getirir.
// Siparişlerle aynı veritabanında: sipariş -> kullanıcı yabancı anahtarı (FK) kurulabilsin diye.
public class SiparisDbContext : IdentityDbContext<Kullanici>, IUnitOfWork
{
    public SiparisDbContext(DbContextOptions<SiparisDbContext> options) : base(options)
    {
    }

    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<Bildirim> Bildirimler => Set<Bildirim>();
    public DbSet<OutboxMesaji> OutboxMesajlari => Set<OutboxMesaji>();
    public DbSet<IslenenMesaj> IslenenMesajlar => Set<IslenenMesaj>();

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        OlaylariOutboxaYaz();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken ct = default)
    {
        OlaylariOutboxaYaz();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, ct);
    }

    // Varlıkların ürettiği olaylar, verinin kendisiyle aynı kayıtta outbox tablosuna yazılır.
    // Mesaj hemen gönderilmez: RabbitMQ kapalı olsa bile kaybolmaz, Worker sonra gönderir.
    private void OlaylariOutboxaYaz()
    {
        var varliklar = ChangeTracker.Entries<TemelVarlik>().Select(e => e.Entity).ToList();
        foreach (var varlik in varliklar)
        {
            foreach (var olay in varlik.Olaylar.OfType<SiparisOlusturuldu>())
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
