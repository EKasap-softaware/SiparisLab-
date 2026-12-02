using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SiparisLab.Api;
using SiparisLab.Api.HataIsleyiciler;
using SiparisLab.Application;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Veritabani;

var builder = WebApplication.CreateBuilder(args);

var baglantiMetni = builder.Configuration.GetConnectionString("Siparis")
    ?? throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı.");
var rabbitMq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();

// JWT anahtarı yoksa ya da kısaysa uygulama hiç açılmasın: imzasız/zayıf token'la çalışan bir Api'den iyidir.
var jwt = builder.Configuration.GetSection("Jwt").Get<JwtAyarlari>() ?? new JwtAyarlari();
if (Encoding.UTF8.GetByteCount(jwt.Anahtar) < JwtAyarlari.EnKisaAnahtarUzunlugu)
    throw new InvalidOperationException(
        $"Jwt:Anahtar en az {JwtAyarlari.EnKisaAnahtarUzunlugu} bayt olmalı (appsettings.Development.json ya da Jwt__Anahtar).");

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Tüm hatalar (400, 401, 403, 404, 409, 500) aynı ProblemDetails biçiminde döner.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainHatasiIsleyici>();
builder.Services.AddExceptionHandler<YetkiHatasiIsleyici>();
builder.Services.AddExceptionHandler<EszamanlilikHatasiIsleyici>();

// Identity'nin yalnızca çekirdeği: kullanıcı/rol tabloları ve şifre kontrolü. Cookie yok, Api token kullanır.
// Şifre ve kilitlenme kuralları KimlikSecenekleri'nde (Web ile ortak).
builder.Services.AddIdentityCore<Kullanici>(KimlikSecenekleri.Uygula)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SiparisDbContext>()
    .AddSignInManager();   // CheckPasswordSignInAsync: şifre + kilitlenme kontrolü

// Kimlik doğrulama (authentication): "Authorization: Bearer <token>" başlığını okur, imzayı ve süreyi doğrular.
builder.Services.AddSingleton(jwt);
builder.Services.AddSingleton<TokenUretici>();
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false;   // "sub", "role" gibi kısa adlar uzun URI'lere çevrilmesin
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Yayinci,
            ValidateAudience = true,
            ValidAudience = jwt.Hedef,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Anahtar)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),   // varsayılan 5 dk; süresi dolan token o kadar daha geçerli kalmasın
            NameClaimType = KimlikClaimTurleri.AdSoyad,
            RoleClaimType = "role"                  // User.IsInRole("Admin") bu claim'e bakar
        };
    });
// Yetkilendirme (authorization): "bu kişi bu işi yapabilir mi?" ([Authorize] ve servisteki kurallar)
builder.Services.AddAuthorization();

// OpenAPI: uç noktaların makinece okunur tarifi. BearerGuvenlikSemasi Scalar'a token alanı ekler.
builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerGuvenlikSemasi>());

// Sağlık kontrolü: Docker/Kubernetes/yük dengeleyici "uygulama ayakta mı?" diye /health'e sorar.
builder.Services.AddHealthChecks();

builder.Services.AltyapiEkle(baglantiMetni, rabbitMq);
builder.Services.UygulamaEkle();

var app = builder.Build();

// Admin hesabının şifresi yoksa gizli ayardan (Admin:Sifre) verilir; varsa dokunulmaz.
await KimlikTohumlayici.AdminSifresiniAyarlaAsync(app.Services);

app.UseExceptionHandler();
app.UseStatusCodePages();   // gövdesiz 401/403/404 yanıtlarına da ProblemDetails gövdesi yazar

if (app.Environment.IsDevelopment())
{
    // Api belgesi ve test arayüzü yalnızca geliştirmede açık; üretimde (Docker imajı) kapalı.
    app.MapOpenApi();                 // http://localhost:5213/openapi/v1.json
    app.MapScalarApiReference();      // http://localhost:5213/scalar
}

app.UseDefaultFiles();
app.UseStaticFiles();

// Sıra önemli: önce "kimsin?" (authentication), sonra "yapabilir misin?" (authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.Run();
