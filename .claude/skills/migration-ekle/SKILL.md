---
name: migration-ekle
description: Model (varlık ya da EF yapılandırması) değiştiğinde EF Core migration'ı doğru adımlarla ekler ve doğrular. "Migration ekle", "şemayı güncelle", "yeni sütun ekle" isteklerinde kullan.
---

# Migration ekle

1. `git status` ile model değişikliğinin (Domain/Infrastructure yapılandırması) hazır olduğunu gör. Bekleyen başka migration yoksa devam et.
2. Aracı geri yükle: `dotnet tool restore`. Api'yi derle: `dotnet build src/SiparisLab.Api` (bin eskiyse PendingModelChangesWarning çıkar).
3. Migration üret (kullanıcı çalıştırır, sen komutu ver):
   `dotnet ef migrations add <PascalCaseAd> -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api`
4. Üretilen `Up`/`Down` dosyasını oku: beklenmeyen DROP, sahte UPDATE (HasData'da `Guid.NewGuid()` ya da `DateTime.Now` yok mu?) var mı?
5. Yerelde uygula: `dotnet ef database update -p ... -s ...`. Docker'da migration imajı aynı işi yapar.
6. `CHANGELOG.md`'ye migration adını ve "database update gerekir" notunu yaz. Api, Web ve Worker birlikte güncellenmeli.
7. Eski bir migration'ı **düzenleme**; hata varsa yenisini ekle.
