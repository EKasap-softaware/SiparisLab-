// src/SiparisLab.Worker/Program.cs
using SiparisLab.Application;
using SiparisLab.Infrastructure;
using SiparisLab.Worker;

var builder = Host.CreateApplicationBuilder(args);//uygulama aç?l?rken bu servicesi de ba?alt...

var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();// Add RabbitMQ settings to the service collection
builder.Services.AddSingleton(rabbitMq);
builder.Services.AddSingleton<ISiparisOlusturulduIsleyici, LogIsleyici>();
builder.Services.AddHostedService<SiparisOlayiTuketici>();

builder.Build().Run();