using SiparisLab.Application;
using SiparisLab.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var baglantiMetni=builder.Configuration.GetConnectionString("Siparis")??throw new InvalidOperationException("ConnectionStrings:Siparis bulunamadı.");
var rabbitmq = builder.Configuration.GetSection("RabbitMq").Get<RabbitMqAyarlari>() ?? new RabbitMqAyarlari();


// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AltyapiEkle(baglantiMetni,rabbitmq);
builder.Services.UygulamaEkle();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Siparisler}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
