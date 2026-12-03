using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SiparisLab.Mcp.Istemci;

var builder = Host.CreateApplicationBuilder(args);

// stdio sunucusunda standart çıktı yalnızca MCP mesajları içindir; loglar hata çıktısına (stderr) gider.
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

var ayarlar = McpAyarlari.OrtamDegiskenlerinden();
// Tek istemci örneği: alınan token araç çağrıları arasında yeniden kullanılır. Sunucuyu tek kişi kullanır.
builder.Services.AddSingleton(new SiparisApiIstemcisi(
    new HttpClient { BaseAddress = new Uri(ayarlar.ApiAdresi), Timeout = TimeSpan.FromSeconds(30) },
    ayarlar));

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();
