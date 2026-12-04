namespace SiparisLab.Api.IntegrationTests.Veritabani;

// Gerçek PostgreSQL isteyen test. Ortam değişkeni yoksa atlanır; böylece "dotnet test" Docker'sız da çalışır.
public sealed class PostgresGerektirirAttribute : FactAttribute
{
    public const string Degisken = "SIPARISLAB_TEST_DB";

    public PostgresGerektirirAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Degisken)))
            Skip = $"{Degisken} tanımlı değil.";
    }
}
