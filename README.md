# SiparisLab

Sipariş oluşturan, ödeyen ve iptal eden küçük bir .NET 9 sistemi. Siparişler PostgreSQL'e yazılır, "sipariş oluşturuldu" olayı RabbitMQ üzerinden bir arka plan servisine (Worker) iletilir.

Amaç: katmanlı mimari, EF Core, birim testi ve mesaj kuyruğunu (RabbitMQ) birlikte, gerçekçi bir akışta göstermek.

**Teknolojiler:** .NET 9, ASP.NET Core Web API, Entity Framework Core 9 (Npgsql), PostgreSQL 16, RabbitMQ 3 (RabbitMQ.Client 7), xUnit, Moq, Docker Compose.

## Mimari

```
src/
  SiparisLab.Domain          Siparis ve iş kuralları (hiçbir şeye bağımlı değil)
  SiparisLab.Application     Servisler ve arayüzler (ISiparisYazici, ISiparisOkuyucu, ISiparisOlayYayinlayici)
  SiparisLab.Infrastructure  EF Core, repository, RabbitMQ gerçek kodu
  SiparisLab.Api             Web API, hata işleyiciler, basit test ekranı (wwwroot/index.html)
  SiparisLab.Worker          Kuyruğu dinleyen servis
tests/
  SiparisLab.Tests           xUnit + Moq + EF InMemory
```

Bağımlılık oku içe doğrudur: `Api`/`Worker` -> `Infrastructure` -> `Application` -> `Domain`. Application, EF Core ve RabbitMQ'yu hiç tanımaz; arayüzleri Infrastructure uygular ve Api/Worker `Program.cs` içinde bağlar (composition root).

**Sipariş oluşturma akışı:** `POST /api/siparisler` -> `SiparisServisi` -> veritabanına kaydet -> `SiparisOlusturuldu` olayını RabbitMQ'ya yaz -> Worker mesajı alır, işleyicileri çalıştırır (log, e-posta simülasyonu), işlem bitince onay (ack) verir.

## Çalıştırma

Gereksinimler: .NET 9 SDK ve Docker.

1. **Şifreleri ver.** `.env.example` dosyasını `.env` olarak kopyala ve değerleri doldur (`.env` git'e girmez):
   ```powershell
   Copy-Item .env.example .env
   ```
2. **PostgreSQL ve RabbitMQ'yu başlat:**
   ```powershell
   docker compose up -d
   ```
3. **Uygulama sırlarını ver** (şifreler repoda tutulmaz; `dotnet user-secrets` ya da ortam değişkeni kullanılır):
   ```powershell
   dotnet user-secrets set "ConnectionStrings:Siparis" "Host=localhost;Port=5432;Database=projemdb;Username=postgres;Password=<POSTGRES_PASSWORD>" --project src/SiparisLab.Api
   dotnet user-secrets set "RabbitMq:Sifre" "<RABBITMQ_PASSWORD>" --project src/SiparisLab.Api
   dotnet user-secrets set "RabbitMq:Sifre" "<RABBITMQ_PASSWORD>" --project src/SiparisLab.Worker
   ```
   Docker/CI ortamında aynı değerler `ConnectionStrings__Siparis` ve `RabbitMq__Sifre` ortam değişkenleriyle verilir.
4. **Veritabanı tablolarını oluştur:**
   ```powershell
   dotnet tool restore
   dotnet ef database update -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api
   ```
5. **Çalıştır** (iki ayrı terminal):
   ```powershell
   dotnet run --project src/SiparisLab.Api --launch-profile http
   dotnet run --project src/SiparisLab.Worker
   ```
   Test ekranı: `http://localhost:5213/`. RabbitMQ yönetim paneli: `http://localhost:15672`.

## API

| Yöntem | Adres | Açıklama | Yanıt |
| --- | --- | --- | --- |
| POST | `/api/siparisler` | Sipariş oluştur (`musteriAdi`, `tutar`) | 201, geçersizse 400 |
| GET | `/api/siparisler?durum=Yeni` | Listele, isteğe bağlı duruma göre filtre | 200 |
| GET | `/api/siparisler/{id}` | Tek sipariş | 200 / 404 |
| POST | `/api/siparisler/{id}/ode` | Siparişi öde | 204 / 404 / 400 (zaten ödendi ya da iptal) |
| POST | `/api/siparisler/{id}/iptal` | Siparişi iptal et | 204 / 404 / 400 (ödenmiş sipariş iptal edilemez) |

İş kuralı ihlalleri `400` ve `{ "hata": "..." }` döner; aynı siparişi eşzamanlı değiştirme çakışması `409` döner.

## Testler

```powershell
dotnet test
```

Domain kuralları, servisler (Moq ile sahte repository ve yayınlayıcı), hata işleyiciler ve `EfSiparisRepository` (EF InMemory) test edilir. Testler Docker gerektirmez.

## Tasarım kararları

- **Kurallar entity'nin içinde:** `Siparis` geçersiz oluşturulamaz (constructor kontrolü), durum yalnızca `Ode()` ve `IptalEt()` ile değişir (`private set`).
- **Okuma ve yazma arayüzleri ayrı:** `ISiparisOkuyucu` ve `ISiparisYazici`; ödeme ve iptal servisleri yeni sınıflar olarak eklendi, eski kod değişmedi.
- **Mesaj kaybolmasın:** durable kuyruk, persistent mesaj, manuel onay (`autoAck: false`), `prefetch = 1`.
- **Zehirli mesaj sonsuz döngüye girmesin:** işlenemeyen mesaj `Nack(requeue: false)` ile reddedilir ve dead-letter ayarıyla `siparis-olaylari.hata` kuyruğuna taşınır.
- **Eşzamanlı değişiklik:** PostgreSQL `xmin` sütunu eşzamanlılık belirteci olarak kullanılır; aynı siparişi iki istek aynı anda değiştirirse ikincisi `409` alır.
- **Sırlar repoda yok:** şifreler `.env` ve `dotnet user-secrets` ile verilir.

## Bilinen sınırlar ve sonraki adımlar

- **Outbox deseni yok:** sipariş veritabanına yazıldıktan sonra RabbitMQ erişilemezse olay yayınlanamaz ve tutarsızlık oluşur.
- **Idempotency yok:** mesaj en az bir kez teslim edilir (at-least-once); aynı mesaj iki kez gelirse işleyiciler iki kez çalışır.
- Listeleme sayfalama yapmaz.
- RabbitMQ.Client elle kullanılıyor; MassTransit'e geçiş denenebilir.
- CI (GitHub Actions) henüz eklenmedi.
