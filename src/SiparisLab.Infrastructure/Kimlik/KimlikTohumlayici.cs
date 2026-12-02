// src/SiparisLab.Infrastructure/Kimlik/KimlikTohumlayici.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace SiparisLab.Infrastructure;

// Migration admin hesabını ŞİFRESİZ oluşturur (şifre git'e girmesin diye).
// Uygulama açılırken bu sınıf gizli ayardaki Admin:Sifre ile şifreyi bir kez verir.
// Şifre zaten varsa hiçbir şey yapmaz (idempotent): her açılışta güvenle çalışır.
public static class KimlikTohumlayici
{
    public static async Task AdminSifresiniAyarlaAsync(IServiceProvider servisler)
    {
        using var kapsam = servisler.CreateScope();
        var log = kapsam.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(KimlikTohumlayici));
        var ayarlar = kapsam.ServiceProvider.GetRequiredService<IConfiguration>();
        var kullanicilar = kapsam.ServiceProvider.GetRequiredService<UserManager<Kullanici>>();

        Kullanici? admin;
        try
        {
            admin = await kullanicilar.FindByIdAsync(KimlikTohumlari.AdminId);
        }
        catch (Exception hata)   // veritabanı kapalı ya da tablo yoksa uygulama yine açılsın, sadece uyarsın
        {
            log.LogWarning("Kullanıcı tablosu okunamadı; 'dotnet ef database update' çalıştırıldı mı? ({Hata})", hata.Message);
            return;
        }

        if (admin is null)
        {
            log.LogWarning("Admin hesabı bulunamadı; migration'lar uygulanmamış olabilir.");
            return;
        }

        if (admin.PasswordHash is not null)
            return;   // şifre daha önce verilmiş

        var sifre = ayarlar["Admin:Sifre"];
        if (string.IsNullOrWhiteSpace(sifre))
        {
            log.LogWarning("Admin şifresi verilmemiş (Admin:Sifre). Admin hesabıyla giriş yapılamaz.");
            return;
        }

        var sonuc = await kullanicilar.AddPasswordAsync(admin, sifre);
        if (sonuc.Succeeded)
            log.LogInformation("Admin şifresi ayarlandı ({Eposta}).", KimlikTohumlari.AdminEposta);
        else
            log.LogWarning("Admin şifresi ayarlanamadı: {Hatalar}", string.Join(" ", sonuc.Errors.Select(e => e.Description)));
    }
}
