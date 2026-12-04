using Microsoft.EntityFrameworkCore;
using Npgsql;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Api.IntegrationTests.Veritabani;

// Her test kendi geçici veritabanını kurar (migration'larla) ve sonunda yalnızca onu siler.
// Verilen bağlantıdaki asıl veritabanına dokunulmaz.
internal sealed class PostgresVeritabani : IAsyncDisposable
{
    private readonly DbContextOptions<SiparisDbContext> _secenekler;

    private PostgresVeritabani(DbContextOptions<SiparisDbContext> secenekler) => _secenekler = secenekler;

    public SiparisDbContext Baglam() => new(_secenekler);

    public static async Task<PostgresVeritabani> KurAsync()
    {
        var baglanti = new NpgsqlConnectionStringBuilder(Environment.GetEnvironmentVariable(PostgresGerektirirAttribute.Degisken))
        {
            Database = $"siparislab_test_{Guid.NewGuid():N}"
        };
        var veritabani = new PostgresVeritabani(
            new DbContextOptionsBuilder<SiparisDbContext>().UseNpgsql(baglanti.ConnectionString).Options);

        await using var db = veritabani.Baglam();
        await db.Database.MigrateAsync();
        return veritabani;
    }

    public async ValueTask DisposeAsync()
    {
        await using var db = Baglam();
        await db.Database.EnsureDeletedAsync();
    }
}
