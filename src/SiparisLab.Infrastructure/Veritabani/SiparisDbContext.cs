using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure.Veritabani;

// IdentityDbContext: kullanıcı, rol, kullanıcı-rol vb. tabloları (AspNetUsers, AspNetRoles...) hazır getirir.
// Siparişlerle aynı veritabanında: sipariş -> kullanıcı yabancı anahtarı (FK) kurulabilsin diye.
public class SiparisDbContext : IdentityDbContext<Kullanici>
{
    public SiparisDbContext(DbContextOptions<SiparisDbContext> options) : base(options)
    {
    }

    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<OutboxMesaji> OutboxMesajlari => Set<OutboxMesaji>();
    public DbSet<IslenenMesaj> IslenenMesajlar => Set<IslenenMesaj>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // önce Identity tabloları; atlanırsa anahtarlar tanımsız kalır
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiparisDbContext).Assembly);
    }
}
