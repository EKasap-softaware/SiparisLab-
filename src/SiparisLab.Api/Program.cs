// src/SiparisLab.Api/Program.cs
using System.Text.Json.Serialization;
using SiparisLab.Api;
using SiparisLab.Application;
using SiparisLab.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var baglantiMetni = builder.Configuration.GetConnectionString("Siparis")
    ?? throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı.");
var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainHatasiIsleyici>();
builder.Services.AddExceptionHandler<EszamanlilikHatasiIsleyici>();
builder.Services.AltyapiEkle(baglantiMetni,rabbitMq);
builder.Services.AddScoped<SiparisServisi>();
builder.Services.AddScoped<SiparisOdemeServisi>();
builder.Services.AddScoped<SiparisIptalServisi>();
builder.Services.AddScoped<SiparisSorguServisi>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.Run();