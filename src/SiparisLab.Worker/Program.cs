using SiparisLab.Application.Arayuzler;
using SiparisLab.Infrastructure;
using SiparisLab.Worker;
using SiparisLab.Worker.Isleyiciler;

var builder = Host.CreateApplicationBuilder(args);

// Bu bilgisayara özel sırlar (RabbitMQ şifresi). Dosya git'e ve Docker imajına girmez.
// Dosya yoksa (CI, konteyner) atlanır; şifre o ortamlarda ortam değişkeniyle verilir.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);

var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.AddSingleton(rabbitMq);
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, LogIsleyici>();
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, EpostaIsleyici>();
builder.Services.AddHostedService<SiparisOlayiTuketici>();

builder.Build().Run();
