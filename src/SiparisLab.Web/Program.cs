using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using SiparisLab.Application;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Sohbet;
using SiparisLab.Infrastructure.Veritabani;

var builder = WebApplication.CreateBuilder(args);

var baglantiMetni=builder.Configuration.GetConnectionString("Siparis")??throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı.");
var rabbitmq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();


// Add services to the container.
builder.Services.AddControllersWithViews();

// Identity: kullanıcı/rol tabloları, şifre hash'leme, giriş/çıkış ve oturum cookie'si.
// Şifre ve kilitlenme kuralları KimlikSecenekleri'nde (Api ile ortak).
builder.Services.AddIdentity<Kullanici, IdentityRole>(KimlikSecenekleri.Uygula)
    .AddEntityFrameworkStores<SiparisDbContext>()
    .AddDefaultTokenProviders()
    .AddErrorDescriber<TurkceKimlikHatalari>()
    .AddClaimsPrincipalFactory<KullaniciClaimsFactory>();   // cookie'ye "ad_soyad" da yazılsın

// Oturum cookie'si: giriş yapmamış kişi korumalı sayfaya girerse LoginPath'e yönlendirilir.
builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/Hesap/Giris";
    o.LogoutPath = "/Hesap/Cikis";
    o.AccessDeniedPath = "/Hesap/ErisimYok";
    o.Cookie.Name = "SiparisLab.Oturum";
    o.Cookie.HttpOnly = true;              // JavaScript cookie'yi okuyamaz (XSS ile çalınamaz)
    o.ExpireTimeSpan = TimeSpan.FromHours(8);
    o.SlidingExpiration = true;            // kullanıldıkça süre uzar
});

builder.Services.AltyapiEkle(baglantiMetni,rabbitmq);
builder.Services.UygulamaEkle();
// Sağ alttaki sohbet kutusu: ayarlar "Langflow" ve "Mongo" bölümlerinden (sırlar git'e girmeyen dosyada).
builder.Services.SohbetEkle(
    builder.Configuration.GetSection("Langflow").Get<LangflowAyarlari>() ?? new LangflowAyarlari(),
    builder.Configuration.GetSection("Mongo").Get<MongoAyarlari>() ?? new MongoAyarlari());
var app = builder.Build();

// Admin hesabının şifresi yoksa gizli ayardan (Admin:Sifre) verilir; varsa dokunulmaz.
await KimlikTohumlayici.AdminSifresiniAyarlaAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// Kültürü bilgisayarın ayarına bırakma: form değerleri ("149,90"), para birimi (₺) ve tarihler hep Türkçe.
var turkce = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkce),
    SupportedCultures = [turkce],
    SupportedUICultures = [turkce]
});
app.UseRouting();

// Sıra önemli: önce cookie'den "kimsin?" (authentication), sonra "girebilir misin?" (authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Siparisler}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
