# Ders 05: Kalite adımları

## Sorun
Liste her seferinde tüm tabloyu çekiyordu. Web controller'ı test edilmiyordu. InMemory testleri gerçek veritabanının davranışını (xmin, yabancı anahtar) göstermiyordu. Biçim kuralları yazılıydı ama kimse denetlemiyordu.

## Kavramlar
- **Sayfalama:** listeyi parça parça vermek. SQL'de `OFFSET`/`LIMIT`, EF'te `Skip`/`Take`.
- **Birim testi / entegrasyon testi:** tek parçayı sahtelerle denemek / parçaları gerçek bağımlılıkla denemek.
- **Kapsam (coverage):** testlerin çalıştırdığı satır oranı. Yüksek olması doğruluğu kanıtlamaz.
- **Biçim kontrolü:** `dotnet format --verify-no-changes` dosyaları değiştirmez, uymayan varsa hata verir.

## Dosyalar

| Dosya | Ne için |
| --- | --- |
| `Application/Sayfalama/SayfaIstegi.cs`, `Sayfa.cs` | İstek sınırları ve sonuç |
| `ISiparisOkuyucu`, `SiparisSorguServisi`, `EfSiparisRepository` | `SayfaGetirAsync` |
| Web `SiparislerController`, `Views/Siparisler/Index.cshtml` | Sayfa çubuğu |
| Api `SiparislerController` | İsteğe bağlı `sayfa`, `boyut` |
| `tests/.../Web`, `tests/.../Entegrasyon` | Yeni testler |
| `.github/workflows/ci.yml` | Biçim, PostgreSQL servisi, kapsam |
| `.github/pull_request_template.md` | PR kontrol listesi |

Diğer `.cs` dosyalarındaki değişiklik yalnızca `dotnet format` sonucudur (BOM, boşluk, satır sonu).

## Neden böyle
- Api'de sayfalama isteğe bağlı: yanıt gövdesi dizi kaldı, MCP sunucusu ve eski istemciler bozulmadı.
- Boyut en fazla 100: tek istekle tüm tablo çekilemesin.
- Sıralamaya `Id` eklendi: tarihi aynı kayıtlar sayfalar arasında yer değiştirmesin.
- Entegrasyon testi değişken yoksa atlanır: `dotnet test` Docker'sız çalışmaya devam eder.

## Çıkan hatalar
- İlk gerçek PostgreSQL denemesinde `DbUpdateException`: test var olmayan bir müşteriye sipariş yazıyordu. InMemory yabancı anahtarı denetlemez.
- `dotnet format --verify-no-changes` onlarca dosyada hata veriyordu; `dotnet format` ile düzeltildi.

## Deneme
3 Aralık 2026'da: 109 test yeşil (PostgreSQL ile); değişkensiz 107 yeşil, 2 atlandı; satır kapsamı %51,1. Konteynerde Api `?sayfa=1&boyut=1` 1 kayıt ve toplam 12; Web 1. sayfa 10, 2. sayfa 2 satır. Güncellenen CI dosyası GitHub'da henüz çalışmadı.
