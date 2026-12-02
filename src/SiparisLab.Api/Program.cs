// src/SiparisLab.Api/Program.cs
using System.Text.Json.Serialization;
using Scalar.AspNetCore;
using SiparisLab.Api;
using SiparisLab.Application;
using SiparisLab.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var baglantiMetni = builder.Configuration.GetConnectionString("Siparis")
    ?? throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı.");
var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Tüm hatalar (400 doğrulama, 400 iş kuralı, 404, 409, 500) aynı ProblemDetails biçiminde döner.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainHatasiIsleyici>();
builder.Services.AddExceptionHandler<EszamanlilikHatasiIsleyici>();

// OpenAPI: uç noktaların makinece okunur tarifi (/openapi/v1.json). Scalar bunu test arayüzüne çevirir.
builder.Services.AddOpenApi();

// Sağlık kontrolü: Docker/Kubernetes/yük dengeleyici "uygulama ayakta mı?" diye /health'e sorar.
builder.Services.AddHealthChecks();

builder.Services.AltyapiEkle(baglantiMetni, rabbitMq);
builder.Services.UygulamaEkle();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();   // gövdesiz 404/405 yanıtlarına da ProblemDetails gövdesi yazar

if (app.Environment.IsDevelopment())
{
    // Api belgesi ve test arayüzü yalnızca geliştirmede açık; üretimde (Docker imajı) kapalı.
    app.MapOpenApi();                 // http://localhost:5213/openapi/v1.json
    app.MapScalarApiReference();      // http://localhost:5213/scalar
}

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
