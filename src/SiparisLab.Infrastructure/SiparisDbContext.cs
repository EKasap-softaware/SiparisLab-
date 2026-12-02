// src/SiparisLab.Infrastructure/SiparisDbContext.cs
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure;

// IdentityDbContext: kullanıcı, rol, kullanıcı-rol vb. tabloları (AspNetUsers, AspNetRoles...) hazır getirir.
// Siparişlerle aynı veritabanında: sipariş -> kullanıcı yabancı anahtarı (FK) kurulabilsin diye.
public class SiparisDbContext : IdentityDbContext<Kullanici>
{
    public SiparisDbContext(DbContextOptions<SiparisDbContext> options) : base(options)
    {
    }

    public DbSet<Siparis> Siparisler => Set<Siparis>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);   // önce Identity tabloları; atlanırsa anahtarlar tanımsız kalır
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiparisDbContext).Assembly);
    }
}
