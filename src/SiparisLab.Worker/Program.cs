using SiparisLab.Application.Arayuzler;
using SiparisLab.Infrastructure;
using SiparisLab.Worker;
using SiparisLab.Worker.Isleyiciler;

var builder = Host.CreateApplicationBuilder(args);

// Bu bilgisayara özel sırlar (veritabanı ve RabbitMQ). Dosya git'e ve Docker imajına girmez.
// Dosya yoksa (CI, konteyner) atlanır; değerler o ortamlarda ortam değişkeniyle verilir.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

var baglantiMetni = builder.Configuration.GetConnectionString("Siparis")
    ?? throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı (Worker outbox için veritabanına bağlanır).");
var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.MesajIslemeEkle(baglantiMetni, rabbitMq);
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, LogIsleyici>();
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, EpostaIsleyici>();
builder.Services.AddHostedService<OutboxGondericiServisi>();
builder.Services.AddHostedService<SiparisOlayiTuketici>();

builder.Build().Run();
