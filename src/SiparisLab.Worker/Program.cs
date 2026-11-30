// src/SiparisLab.Worker/Program.cs
using SiparisLab.Application;
using SiparisLab.Infrastructure;
using SiparisLab.Worker;

var builder = Host.CreateApplicationBuilder(args);

var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.AddSingleton(rabbitMq);
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, LogIsleyici>();
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, EpostaIsleyici>();
builder.Services.AddHostedService<SiparisOlayiTuketici>();

builder.Build().Run();
