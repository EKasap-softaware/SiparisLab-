using SiparisLab.Application;
using SiparisLab.Infrastructure;
using SiparisLab.Worker;

var builder = Host.CreateApplicationBuilder(args);

// Bu bilgisayara özel sırlar (veritabanı ve RabbitMQ). Dosya git'e ve Docker imajına girmez.
// Dosya yoksa (CI, konteyner) atlanır; değerler o ortamlarda ortam değişkeniyle verilir.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

var baglantiMetni = builder.Configuration.GetConnectionString("Siparis")
    ?? throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı (Worker outbox için veritabanına bağlanır).");
var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.MesajlasmaEkle(baglantiMetni, rabbitMq);   // veritabanı + RabbitMQ
builder.Services.MesajIslemeEkle();                          // gelen mesajda yapılacak işler
builder.Services.AddHostedService<OutboxWorker>();
builder.Services.AddHostedService<BildirimWorker>();
builder.Services.AddHostedService<TemizlikWorker>();

builder.Build().Run();
