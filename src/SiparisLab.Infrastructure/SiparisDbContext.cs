// src/SiparisLab.Infrastructure/SiparisDbContext.cs
using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain;

namespace SiparisLab.Infrastructure;

public class SiparisDbContext : DbContext
{
    public SiparisDbContext(DbContextOptions<SiparisDbContext> options) : base(options)
    {
    }

    public DbSet<Siparis> Siparisler => Set<Siparis>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SiparisDbContext).Assembly);
    }
}