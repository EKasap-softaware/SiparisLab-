# SiparisLab

Sipariş ve personel işlerini yürüten küçük bir .NET 9 şirket yönetimi sistemi: sipariş oluşturma, ödeme ve iptal; departman ve personel kayıtları; izin talebi ve yönetici onayı. Siparişler PostgreSQL'e yazılır, "sipariş oluşturuldu" olayı RabbitMQ üzerinden bir arka plan servisine (Worker) iletilir. Aynı iş kuralları hem bir REST API'den (JSON) hem de bir MVC web arayüzünden (HTML) kullanılır.

Amaç: katmanlı mimari, EF Core, birim testi, mesaj kuyruğu (RabbitMQ) ve CI/CD'yi birlikte, gerçekçi bir akışta göstermek.

**Teknolojiler:** .NET 9, ASP.NET Core (Web API ve MVC), Entity Framework Core 9 (Npgsql), PostgreSQL 16, RabbitMQ 3 (RabbitMQ.Client 7), xUnit, Moq, Docker, GitHub Actions.

## Mimari

```
SiparisLab.sln
Directory.Build.props        Bütün projelerin ortak ayarları
src/
  SiparisLab.Domain          Saf iş kuralları, dış bağımlılık yok
    Ortak/                   BaseEntity, IDomainOlayi, Hatalar, Roller
    Siparisler/              Siparis (aggregate root), SiparisDurumu, Olaylar/SiparisOlusturuldu
    Departmanlar/ Personeller/
    Izinler/                 IzinTalebi, IzinDurumu, Olaylar/IzinSonuclandi
    Bildirimler/             Bildirim
  SiparisLab.Application     İş akışları
    Interfaces/              ISiparisRepository, IUnitOfWork, IBildirimGonderici...
    Siparisler/              SiparisService, SiparisDtolari
    Departmanlar/            DepartmanService, DepartmanDtolari
    Personeller/             PersonelService, PersonelDtolari
    Izinler/                 IzinService, IzinDtolari
    Bildirimler/             BildirimService (listeler), OlayBildirimService (Worker)
    Sohbet/ Ortak/
    DependencyInjection.cs
  SiparisLab.Infrastructure  Dış dünya
    Veritabani/              SiparisDbContext, Yapilandirmalar/, Repositories/, Migrations/
    Bildirimler/             SiteIciBildirimGonderici
    Mesajlasma/ Kimlik/ Sohbet/
    DependencyInjection.cs
  SiparisLab.Api             Controllers/, Middleware/HataYakalayici, Kimlik/ (JWT)
  SiparisLab.Web             MVC web arayüzü
  SiparisLab.Worker          OutboxWorker, BildirimWorker
tests/
  SiparisLab.Domain.Tests            Domain kuralları
  SiparisLab.Application.Tests       Servisler (saf unit test, Moq)
  SiparisLab.Infrastructure.Tests    Kimlik, Langflow (saf unit test)
  SiparisLab.Web.Tests               Web controller (saf unit test)
  SiparisLab.Api.Tests               Controller'lar, token, hata cevapları (saf unit test)
  Ortak/                             Test yardımcıları
```

Kod stili kuralları (dosya kapsamlı namespace, using sırası, `_alan` adları) kökteki `.editorconfig`'dedir. Kontrol: `dotnet format style --verify-no-changes`.

Bağımlılık yönü içeriye doğrudur: `Api`/`Web`/`Worker` -> `Infrastructure` -> `Application` -> `Domain`. Application veritabanını ve RabbitMQ'yu bilmez; `Interfaces/` altındaki arayüzlerle konuşur, uygulamaları Infrastructure'dadır. Yol her işte aynıdır: **Controller -> Service -> Repository**. Kayıtlar iki `DependencyInjection.cs` dosyasındadır.

**Sipariş oluşturma akışı (outbox):** `POST /api/siparisler` (ya da Web'deki form) -> `SiparisService.OlusturAsync` -> `Siparis` oluşurken `SiparisOlusturuldu` olayını üretir -> `SiparisDbContext` kaydederken olayı `outbox_mesajlari` tablosuna **aynı kayıtta** yazar -> `OutboxWorker` bekleyen mesajları 2 saniyede bir RabbitMQ'ya gönderir (yayın onayıyla) -> `BildirimWorker` mesajı alır, `OlayBildirimService` müşteriye site içi bildirim yazar (hata olursa 3 deneme) -> onay (ack) verir. İşlenen mesajlar `islenen_mesajlar` tablosunda tutulur: aynı mesaj yeniden gelirse iş tekrarlanmaz. RabbitMQ kapalıyken de sipariş açılır; mesaj açılınca gider. Bildirimler Web'de "Bildirimlerim" sayfasındadır.

**İzin akışı (aynı yol):** personel izin ister (`IzinService.TalepOlusturAsync`) -> yönetici onaylar ya da reddeder -> `IzinTalebi` `IzinSonuclandi` olayını üretir -> outbox -> aynı kuyruk (mesajın `type` etiketi olayın adıdır) -> `BildirimWorker` -> `OlayBildirimService` personele bildirim yazar.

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
3. **Uygulama sırlarını ver** (şifreler repoda tutulmaz).
   - Api ve Worker için `dotnet user-secrets`:
     ```powershell
     dotnet user-secrets set "ConnectionStrings:Siparis" "Host=localhost;Port=5432;Database=projemdb;Username=postgres;Password=<POSTGRES_PASSWORD>" --project src/SiparisLab.Api
     dotnet user-secrets set "ConnectionStrings:Siparis" "Host=localhost;Port=5432;Database=projemdb;Username=postgres;Password=<POSTGRES_PASSWORD>" --project src/SiparisLab.Worker
     dotnet user-secrets set "RabbitMq:Sifre" "<RABBITMQ_PASSWORD>" --project src/SiparisLab.Worker
     ```
   - Web için `src/SiparisLab.Web/appsettings.Development.json` dosyası oluştur (git'e girmez):
     ```json
     {
       "ConnectionStrings": { "Siparis": "Host=localhost;Port=5432;Database=projemdb;Username=postgres;Password=<POSTGRES_PASSWORD>" },
       "RabbitMq": { "Sifre": "<RABBITMQ_PASSWORD>" }
     }
     ```
   - Worker için `user-secrets` yerine yok sayılan `src/SiparisLab.Worker/appsettings.Local.json` dosyası da kullanılabilir: `{ "ConnectionStrings": { "Siparis": "..." }, "RabbitMq": { "Sifre": "<RABBITMQ_PASSWORD>" } }`. Worker veritabanına da bağlanır (outbox). RabbitMQ'ya yalnızca Worker bağlanır.
   - **Giriş için iki sır daha** (Api ve Web'in `appsettings.Development.json` dosyalarına):
     ```json
     {
       "Jwt": { "Anahtar": "<EN_AZ_32_KARAKTER_RASTGELE_METIN>" },
       "Admin": { "Sifre": "<YONETICI_SIFRESI>" }
     }
     ```
     `Jwt:Anahtar` yalnızca Api'de gerekir; yoksa ya da 32 bayttan kısaysa Api açılmaz. `Admin:Sifre` en az 8 karakter, büyük harf, küçük harf ve rakam içermeli; uygulama ilk açılışta `admin@siparislab.local` hesabına bu şifreyi verir. Şifre bir kez verildikten sonra bu ayar değiştirilse de hesap değişmez.
   - Docker/CI ortamında aynı değerler `ConnectionStrings__Siparis`, `RabbitMq__Sifre`, `Jwt__Anahtar` ve `Admin__Sifre` ortam değişkenleriyle verilir.
4. **Veritabanı tablolarını oluştur** (güncelleme çektiysen yeniden çalıştır):
   ```powershell
   dotnet tool restore
   dotnet ef database update -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api
   ```
5. **Çalıştır** (ayrı terminallerde, hepsi isteğe bağlı birleşim):
   ```powershell
   dotnet run --project src/SiparisLab.Api --launch-profile http
   dotnet run --project src/SiparisLab.Web --launch-profile http
   dotnet run --project src/SiparisLab.Worker
   ```
   Üçünü birlikte başlatmak için: VS Code'da Run and Debug'dan **"Api + Web + Worker"**, Visual Studio'da çoklu başlangıç profili.

| Uygulama | Adres |
| --- | --- |
| Web arayüzü | `http://localhost:5270/` |
| Api test ekranı | `http://localhost:5213/` |
| Api belgesi ve deneme arayüzü (Scalar) | `http://localhost:5213/scalar` |
| Api sağlık kontrolü | `http://localhost:5213/health` |
| RabbitMQ yönetim paneli | `http://localhost:15672` |

## Sohbet asistanı (chatbot)

Web'de giriş yapan kullanıcı sağ alttaki **Sohbet** kutusundan yapay zekâ asistanına yazabilir.

```
Tarayıcı -> Web (POST /Sohbet/Sor) -> Langflow (akış) -> LiteLLM -> Ollama (qwen3-vl:4b-instruct)
                                         |
                                      MongoDB (sohbet geçmişi)
```

1. [Ollama](https://ollama.com)'yı bilgisayara kur ve modeli indir: `ollama pull qwen3-vl:4b-instruct`
2. `.env` içine `LITELLM_MASTER_KEY` (`sk-` ile başlar), `MONGO_PASSWORD`, `LANGFLOW_PASSWORD` ve `LANGFLOW_SECRET_KEY` yaz. `LANGFLOW_SECRET_KEY` 32 baytlık url-safe base64 olmalı: `openssl rand -base64 32 | tr '+/' '-_'`
3. `docker compose up -d` (LiteLLM, MongoDB ve Langflow da başlar; model ayarı `litellm/config.yaml`). LiteLLM'in yönetim paneli `http://localhost:4000/ui` (kullanıcı `admin`, şifre `LITELLM_MASTER_KEY`); panel için compose ayrı bir `litellm` veritabanını PostgreSQL'de kullanır.
   **Sanal anahtar:** panelde *Virtual Keys* > *Create New Key* ile `siparis-asistani` modeline izinli bir anahtar oluştur, `.env` içine `LITELLM_VIRTUAL_KEY=sk-...` olarak yapıştır ve `docker compose up -d langflow` çalıştır. Langflow bunu genel değişken olarak okur. Boş bırakırsan geçici olarak master key kullanılır.
4. `http://localhost:7860` adresinde (`siparislab` / `LANGFLOW_PASSWORD`) akışı kur: Chat Input -> **Mongo Hafiza Oku** -> **OpenAI** (Model Name `siparis-asistani`, API Base `http://litellm:4000/v1`, API Key: genel değişken `LITELLM_VIRTUAL_KEY`) -> **Mongo Hafiza Kaydet** -> Chat Output. İki Mongo kutusu özel bileşendir. Akışı sıfırdan kurmak yerine yedeğini içe aktarabilirsin: Langflow'da *Upload / Import flow* -> `langflow/siparis-asistani.json`. Yedekte şifre yoktur; içe aktardıktan sonra OpenAI API Key (`LITELLM_MASTER_KEY`) ve iki Mongo Sifresi (`MONGO_PASSWORD`) alanlarını doldur.
5. Langflow'da API anahtarı oluştur ve `src/SiparisLab.Web/appsettings.Development.json` içine yaz:
   ```json
   "Langflow": { "AkisId": "<AKIS_KIMLIGI>", "ApiAnahtari": "<LANGFLOW_API_ANAHTARI>" }
   ```

| Servis | Adres (yalnızca bu bilgisayardan) |
| --- | --- |
| Langflow | `http://localhost:7860` |
| LiteLLM | `http://localhost:4000` (ağa açık, anahtar ister) |
| MongoDB | `localhost:27017` (veritabanı `siparislab_chat`, koleksiyon `mesajlar`) |

Her kullanıcının sohbet geçmişi kendi kullanıcı kimliğiyle ayrılır.

**Hafıza:**

| Tür | Ne tutar | Nerede |
| --- | --- | --- |
| Kısa süreli | Son 10 mesaj | `mesajlar` koleksiyonu (Langflow okur ve yazar) |
| Uzun süreli | Asistanın otomatik çıkardığı notlar (en yeni 20'si saklanır ve modele gider) | `notlar` koleksiyonu (.NET, `MongoSohbetHafizasi`) |

Hafıza otomatiktir (ChatGPT gibi): kullanıcı kalıcı bir tercih söyleyince model cevabın sonuna `[[HAFIZA: ...]]` ekler, `SohbetService` bunu ayıklayıp kaydeder ve "Hafızama ekledim" der. Sohbet penceresindeki **Hafızam** düğmesi notları listeler; tek tek silinebilir ya da **hepsi (notlar ve sohbet geçmişi) kalıcı olarak silinir**. Web için `appsettings.Development.json` içine MongoDB şifresi de gerekir:

```json
"Mongo": { "Sifre": "<MONGO_PASSWORD>" }
```

**Sipariş bilgisi:** her soruda `SohbetService`, soran kişinin görebildiği siparişlerin özetini (durumlara göre adet ve toplam, en yeni 20 sipariş) akışa gönderir. Müşteri yalnızca kendi siparişlerini, yönetici hepsini sorabilir. Asistan yalnızca okur; sipariş açamaz, ödeyemez, silemez. Küçük model bazen özeti yanlış aktarabilir; kesin bilgi sipariş listesidir. Akışı daha önce kurduysan `langflow/siparis-asistani.json` yedeğini yeniden içe aktar ("Mongo Hafiza Oku" kutusunda "Ek Bilgi" alanı olmalı).

## Claude Code

**Skills:** `.claude/skills/` altında `yeni-ozellik` (test önce geliştirme sırası) ve `her-seyi-ac` (projeyi başlatma) tarifleri vardır.

Ders notları `docs/ders/` klasöründedir.

## Giriş ve yetki

| Rol | Ne yapabilir |
| --- | --- |
| `Musteri` (kayıt olan herkes) | Kendi adına sipariş açar; yalnızca **kendi** siparişlerini görür, öder ve iptal eder |
| `Personel` (hesabını yönetici açar) | İzin ister, yalnızca **kendi** izinlerini görür; sipariş tarafında müşteriyle aynı yetkide |
| `Admin` (`admin@siparislab.local`, tohum verisi) | Bütün siparişleri görür, öder, iptal eder; ödenmiş ya da iptal edilmiş siparişi **siler**. Departman ve personel ekler, izinleri **onaylar ya da reddeder** |

Deneme sırası (Web): yönetici girişi -> **Departmanlar** -> **Personel** (yeni personel) -> çıkış -> personel girişi -> **İzinlerim** -> yönetici girişi -> **İzin talepleri** -> personel girişi -> **Bildirimlerim** (Worker çalışıyor olmalı).

- **Web** oturumu cookie'de tutar (`/Hesap/Kayit`, `/Hesap/Giris`, çıkış menüden). Giriş yapmadan sipariş sayfasına giren kişi giriş sayfasına yönlendirilir, girişten sonra gitmek istediği sayfaya döner.
- **Api** JWT kullanır: `POST /api/hesap/giris` ile token al, sonraki isteklere `Authorization: Bearer <token>` başlığıyla gönder. Scalar'da sağ üstteki kimlik doğrulama alanına token'ı yapıştırman yeterli. Token 60 dakika geçerlidir.
- Başkasının siparişi müşteriye **404** döner (403 değil): böylece başka birinin siparişinin var olup olmadığı bile anlaşılmaz.
- Şifre en az 8 karakter, büyük harf, küçük harf ve rakam içermeli. Art arda 5 hatalı denemede hesap 5 dakika kilitlenir.

## API

Hesap uçları dışındaki bütün uçlar token ister; token yoksa ya da geçersizse **401** döner.

| Yöntem | Adres | Açıklama | Yanıt |
| --- | --- | --- | --- |
| POST | `/api/hesap/giris` | Giriş (`eposta`, `sifre`), token döner | 200 `{ token, gecerlilikSonu }` / 401 |
| GET | `/api/hesap/ben` | Token'ın sahibi (`id`, `adSoyad`, `eposta`, `roller`) | 200 / 401 |
| POST | `/api/siparisler` | Giriş yapan kişi adına sipariş oluştur (`tutar`) | 201, geçersizse 400 |
| GET | `/api/siparisler?durum=Yeni&sayfa=1&boyut=20` | Listele (müşteri kendininkini, admin hepsini). `sayfa`/`boyut` verilmezse tümü; verilirse o sayfa döner, toplam sayı `X-Toplam-Kayit` başlığında (`boyut` en fazla 100) | 200 |
| GET | `/api/siparisler/{id}` | Tek sipariş | 200 / 404 |
| POST | `/api/siparisler/{id}/ode` | Siparişi öde | 204 / 404 / 400 (zaten ödendi ya da iptal) |
| POST | `/api/siparisler/{id}/iptal` | Siparişi iptal et | 204 / 404 / 400 (ödenmiş sipariş iptal edilemez) |
| DELETE | `/api/siparisler/{id}` | Siparişi sil (yalnızca admin; yalnızca ödenmiş ya da iptal edilmiş) | 204 / 404 / 400 (`Yeni` sipariş silinemez) / 403 (admin değil) |
| GET, POST | `/api/departmanlar` | Listele / ekle (`ad`). Yalnızca admin | 200 / 201 / 400 / 403 |
| GET, POST | `/api/personeller` | Listele / ekle (`adSoyad`, `eposta`, `sifre`, `departmanId`, `unvan`, `iseGirisTarihi`). Yalnızca admin | 200 / 201 `{ id }` / 400 / 403 |
| GET | `/api/izinler?durum=Bekliyor` | Admin herkesinkini, diğerleri kendi taleplerini | 200 |
| POST | `/api/izinler` | İzin iste (`baslangic`, `bitis`, `aciklama`). Yalnızca personel | 201 / 400 (ters ya da çakışan tarih) / 403 |
| POST | `/api/izinler/{id}/onayla`, `/reddet` | Yalnızca admin; yalnızca bekleyen talep | 204 / 404 / 400 / 403 / 409 |
| GET | `/health` | Uygulama ayakta mı (token istemez) | 200 `Healthy` |

Yanıtlar `SiparisDto`'dur (`id`, `musteriAdi`, `tutar`, `durum`, `olusturmaTarihi`); Domain nesnesi dışarı verilmez.

Bütün hatalar standart **ProblemDetails** (RFC 9457, `application/problem+json`) biçiminde döner:

```json
{ "title": "İş kuralı ihlali", "status": 400, "detail": "Yeni siparişler silinemez. Önce ödeyin ya da iptal edin.", "traceId": "00-..." }
```

| Durum | Ne zaman |
| --- | --- |
| 400 + `errors` | Biçim hatası (ör. boş `eposta`) |
| 400 + `detail` | İş kuralı ihlali (`DomainHatasi`) |
| 401 | Token yok, geçersiz ya da süresi dolmuş; giriş başarısız |
| 403 | Giriş yapılmış ama yetki yok (`YetkiHatasi`, ör. müşteri silmeye çalıştı) |
| 404 | Sipariş yok ya da başkasının |
| 409 | Aynı sipariş eşzamanlı değiştirildi (`xmin`) |

Örnek istekler: `src/SiparisLab.Api/SiparisLab.Api.http` (Visual Studio ya da VS Code REST Client ile tek tıkla gönderilir).

## Web arayüzü (MVC)

`SiparisLab.Web`, Api ile **aynı handler'ları** kullanır; yalnızca JSON yerine HTML döndürür.

- Kayıt, giriş ve çıkış sayfaları; menüde giriş yapan kişinin adı ve yöneticiyse "Yönetici" rozeti.
- Sipariş listesi, duruma göre filtre, yeni sipariş formu (müşteri adı hesaptan gelir), öde ve iptal düğmeleri (yalnızca "Yeni" siparişlerde), onaylı sil düğmesi (ödenmiş ve iptal edilmiş siparişlerde, yalnızca yöneticiye görünür).
- Biçim kontrolü `[Required]`/`[StringLength]` ile, iş kuralı kontrolü Domain'de: Domain hatası formun üstünde gösterilir (Api'deki 400 karşılığı), eşzamanlılık çakışması liste üstünde uyarı olarak gösterilir (Api'deki 409 karşılığı).
- Durum değiştiren işlemler `POST` + anti-forgery token ile yapılır; kayıttan sonra yönlendirme (PRG) uygulanır, F5 işlemi tekrarlamaz.
- Kültür `tr-TR` sabittir: tutar `149,90`, para birimi `₺`, tarihler Türkçe biçimde görünür.

## Testler

```powershell
dotnet test
dotnet format SiparisLab.sln --verify-no-changes   # CI aynı kontrolü yapar
```

Tüm testler saf unit testtir: veritabanı, HTTP sunucusu ve Docker gerekmez; bağımlılıklar Moq ile taklit edilir. Domain kuralları, servisler (sahiplik ve yetki dahil), controller'lar, token, hata cevapları, kimlik okuma, sohbet ve Langflow yedeği test edilir.

## CI/CD (GitHub Actions)

İki iş akışı var (`.github/workflows/`):

| Dosya | Ne zaman | Ne yapar |
| --- | --- | --- |
| `ci.yml` | PR açılınca ve `main`'e birleşince | Restore, biçim kontrolü (`dotnet format`), derleme, testler |
| `docker.yml` | PR açılınca ve `main`'e birleşince | Api, Worker, Web ve migration imajlarını derler, uygulama imajlarının açılabildiğini kontrol eder; `main`'de GitHub Container Registry'ye (`ghcr.io`) yayınlar (`latest` ve `sha-...` etiketleriyle) |

`main` korumalıdır: değişiklik yalnızca pull request ile girer, `Build ve test` kontrolü yeşil olmalıdır ve birleştirme yöntemi squash'tır.

## Docker

**Her şeyi konteynerde çalıştırmak:** `.env` içine `JWT_ANAHTAR`, `ADMIN_SIFRE`, `LANGFLOW_FLOW_ID` ve `LANGFLOW_API_KEY` de yaz (`.env.example`), sonra:

```bash
docker compose --profile uygulama up -d --build
docker compose --profile uygulama stop api web worker   # uygulamaları durdur, veriler kalır
```

| Servis | Adres |
| --- | --- |
| Api | `http://localhost:8081` |
| Web | `http://localhost:8082` |
| Worker | günlük: `docker compose logs -f worker` |
| migration | veritabanı şemasını günceller ve kapanır (EF migration bundle) |

`docker compose up -d` (profilsiz) yalnızca altyapıyı başlatır. `docker compose down -v` kullanma: veriler silinir.

İmajları yerelde derlemek için (proje kökünde):

```powershell
docker build -f src/SiparisLab.Api/Dockerfile -t siparislab-api:local .
docker build -f src/SiparisLab.Worker/Dockerfile -t siparislab-worker:local .
docker build -f src/SiparisLab.Web/Dockerfile -t siparislab-web:local .
```

Şifre ve adresler imajın içinde değildir, çalıştırırken verilir. Konteynerin içindeki `localhost` bilgisayarın değil konteynerin kendisidir; bilgisayardaki PostgreSQL ve RabbitMQ için `host.docker.internal` kullanılır. Git'e girmeyen bir `.env.api` dosyası oluştur:

```
ConnectionStrings__Siparis=Host=host.docker.internal;Port=5432;Database=projemdb;Username=postgres;Password=<POSTGRES_PASSWORD>
RabbitMq__Host=host.docker.internal
RabbitMq__Sifre=<RABBITMQ_PASSWORD>
Jwt__Anahtar=<EN_AZ_32_KARAKTER_RASTGELE_METIN>
Admin__Sifre=<YONETICI_SIFRESI>
```

ve çalıştır:

```powershell
docker run --rm -p 18080:8080 --env-file .env.api siparislab-api:local
```

## Tasarım kararları

- **Kurallar entity'nin içinde:** `Siparis` geçersiz oluşturulamaz (constructor kontrolü), durum yalnızca `Ode()` ve `IptalEt()` ile değişir (`private set`).
- **Use case başına klasör:** her komut ve sorgu kendi handler'ında; okuma (sorgu) ve yazma (komut) ayrı.
- **Tek iş kuralı, iki yüz:** Api (JSON) ve Web (HTML) aynı Application handler'larını çağırır; kural tekrarı yoktur.
- **Mesaj kaybolmasın:** durable kuyruk, persistent mesaj, manuel onay (`autoAck: false`), `prefetch = 1`.
- **Zehirli mesaj sonsuz döngüye girmesin:** işlenemeyen mesaj `Nack(requeue: false)` ile reddedilir ve dead-letter ayarıyla `siparis-olaylari.hata` kuyruğuna taşınır.
- **Eşzamanlı değişiklik:** PostgreSQL `xmin` sütunu eşzamanlılık belirteci olarak kullanılır; aynı siparişi iki istek aynı anda değiştirirse ikincisi `409` (Web'de uyarı) alır.
- **Sırlar repoda yok:** şifreler, JWT anahtarı ve yönetici şifresi `.env`, `dotnet user-secrets` ve `appsettings.Development.json` ile verilir, hiçbiri git'e girmez. Yönetici hesabı migration'la şifresiz gelir, şifreyi açılışta `KimlikTohumlayici` verir.
- **Kimlik Domain'in dışında:** Identity (`Kullanici`, roller, şifre) Infrastructure'dadır. Domain'deki `Siparis` yalnızca sahibinin kimliğini (`MusteriId`) tutar. "Şu an kim giriş yapmış?" sorusunu `AktifKullanici` cevaplar; Web'de cookie, Api'de JWT doldurur. Sahiplik ve yetki kuralları Application'da durur.
- **Cookie ve JWT birlikte:** tarayıcı için cookie (kolay, HttpOnly), Api istemcileri (ileride chatbot) için JWT (sunucu oturum tutmaz).

## Bilinen sınırlar ve sonraki adımlar

- Teslim hâlâ "en az bir kez": işleyici işi yapıp "işlendi" yazamadan Worker çökerse iş bir kez daha yapılır. Birden çok Worker aynı outbox satırını gönderebilir; tekrarı idempotency karşılar.
- Outbox ve `islenen_mesajlar` tabloları temizlenmiyor; hata kuyruğundaki mesajlar elle incelenir.
- Sohbet özeti listeyi sayfasız çeker.
- Sohbet asistanı siparişleri yalnızca okur (en yeni 20'si ayrıntılı); Langflow akışının yedeği (`langflow/`) elle yenilenir; sohbet kutusu Api'de yok.
- Web'de yalnızca sipariş controller'ının testi var; hesap ve sohbet controller'ları test edilmiyor.
- RabbitMQ.Client elle kullanılıyor; MassTransit'e geçiş denenebilir.
- Gerçek bir sunucuya otomatik dağıtım yok (imajlar yalnızca registry'ye yayınlanır).
