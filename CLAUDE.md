# SiparisLab

Sipariş ve personel (departman, izin) işlerini yürüten .NET 9 şirket yönetimi sistemi: PostgreSQL (EF Core), RabbitMQ (olay + Worker), REST API, MVC arayüz, xUnit testleri, GitHub Actions CI/CD. Bir **öğrenme projesidir**; kullanıcı işe girmek için .NET + EF Core + katmanlı mimari + test + RabbitMQ + CI/CD'yi "nasıl yapılır" düzeyinde öğreniyor.

## Claude nasıl çalışmalı

- **Türkçe yaz.** Terim ve kod adları projedeki gibi kalır.
- **Öğretici ol:** her şeyin **neden** öyle olduğunu söyle, sadece sonucu verme. Komut veya kod anlatmadan önce çalıştır ve doğrula; doğrulamadığını "doğruladım" diye yazma.
- **Öğrenmeyi engelleyen işleri kullanıcıya yaptır:** kod yazmak, test yazmak, git/GitHub akışı (dal, commit, push, PR, merge). Bunları adım adım tarif et, kullanıcı yazsın.
- **Mekanik işleri kendin yap:** dokümantasyon, yapılandırma, şablon temizliği, doğrulama, kopyada derleme/deneme. Kullanıcı "her şeyi sen yap" derse kapsamı o mesajın söylediği kadar tut.
- **Sormadan yapma:** commit, push, PR, silme, geçmiş yeniden yazma, kaydedilmemiş değişikliği geri alma. Kullanıcının çalışma klasöründeki kaydedilmemiş değişikliklere dokunma; denemeleri geçici bir kopyada (klon) yap, işin bitince sil.
- **Şifre ve gizli bilgi** sohbete, koda, commit'e, doc'a yazılmaz. Değerleri ekrana basmadan işle (uzunluk ya da var/yok kontrolü yeterli).
- Komut verirken kullanıcının terminaline dikkat et: genelde **Git Bash**, bazen Visual Studio Package Manager Console (PowerShell) ya da `cmd`. Üçünde tırnak, `\` ve `<` `>` kuralları farklıdır.

## Yapı ve bağımlılık kuralı

| Proje | Rol |
| --- | --- |
| `src/SiparisLab.Domain` | `Ortak/` (`BaseEntity`, `IDomainOlayi`, hatalar, `Roller`), `Siparisler/` (`Siparis`, `Olaylar/SiparisOlusturuldu`), `Departmanlar/`, `Personeller/`, `Izinler/` (`IzinTalebi`, `Olaylar/IzinSonuclandi`), `Bildirimler/`. Hiçbir şeye bağımlı değil |
| `src/SiparisLab.Application` | `Interfaces/` (arayüzler), `Siparisler/`, `Departmanlar/`, `Personeller/`, `Izinler/` (her birinde `...Service` + `...Dtolari`), `Bildirimler/` (`BildirimService`, `OlayBildirimService`), `Sohbet/`, `Ortak/`, `DependencyInjection.cs`. Yalnızca Domain'e bağımlı |
| `src/SiparisLab.Infrastructure` | `Veritabani/` (`SiparisDbContext`, `Yapilandirmalar/`, `Repositories/`, `Migrations/`), `Bildirimler/`, `Mesajlasma/` (RabbitMQ, `OutboxGonderimi`), `Kimlik/` (Identity, `AktifKullanici`), `Sohbet/` (Langflow, MongoDB), `DependencyInjection.cs` |
| `src/SiparisLab.Api` | REST API (JSON), JWT (`Kimlik/`), `Controllers/`, `Middleware/HataYakalayici`, `wwwroot/index.html` |
| `src/SiparisLab.Web` | MVC arayüz (HTML), cookie ile giriş (`HesapController`: Kayit, Giris, Cikis), aynı servisleri kullanır |
| `src/SiparisLab.Worker` | `OutboxWorker` (outbox'ı RabbitMQ'ya gönderir), `BildirimWorker` (kuyruğu dinler) |
| `tests/` | `Domain.Tests`, `Application.Tests`, `Api.Tests`, `Web.Tests` (unit), `Infrastructure.Tests`; ortak yardımcılar `tests/Ortak` |

Bağımlılık yönü: `Api`/`Web`/`Worker` -> `Infrastructure` -> `Application` -> `Domain`. Application'a EF Core, RabbitMQ, ASP.NET bilgisi girmez. Domain'e altyapı bilgisi (xmin, Identity gibi) girmez. Ortak proje ayarları (`net9.0`, nullable) `Directory.Build.props`'tadır; Dockerfile'lar onu restore'dan önce kopyalar.

## Komutlar

```bash
dotnet build
dotnet test
dotnet test --filter "FullyQualifiedName~SiparisServiceTests"   # tek sınıf
docker compose up -d                                                   # PostgreSQL + RabbitMQ (.env gerekir)
dotnet run --project src/SiparisLab.Api --launch-profile http          # http://localhost:5213
dotnet run --project src/SiparisLab.Web --launch-profile http          # http://localhost:5270
dotnet run --project src/SiparisLab.Worker
dotnet tool restore
dotnet ef migrations add Ad -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api
dotnet ef database update   -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api
```

Visual Studio çalışan Api/Web/Worker'ın DLL'lerini kilitler (`MSB3021`); önce durdur ya da kopyada derle.

## Yapılandırma ve sırlar

- `.env` (Docker şifreleri), `.env.api` (Api konteyneri), `src/SiparisLab.Web/appsettings.Development.json`: **git'e girmez**. `.env.example` şablondur.
- Api ve Worker: `dotnet user-secrets` (`ConnectionStrings:Siparis`, `RabbitMq:Sifre`). Api'de ayrıca `Jwt:Anahtar` (en az 32 bayt; yoksa Api açılmaz), Api ve Web'de `Admin:Sifre` (ilk açılışta admin hesabına verilir). Docker/CI: `ConnectionStrings__Siparis`, `RabbitMq__Sifre`, `RabbitMq__Host`, `Jwt__Anahtar`, `Admin__Sifre` ortam değişkenleri. İmajın içinde şifre yoktur.
- `src/SiparisLab.Worker/appsettings.Local.json` (Worker şifresi; `Program.cs` her ortamda okur, varsa) ve Api/Web `appsettings.Development.json`: git'e ve Docker imajına girmez.
- `appsettings.json` dosyalarında şifre alanları boştur; bir şifreyi oraya yazma. Worker'ın `appsettings.Development.json` dosyası git'te izleniyor: ona da şifre yazma.

## Kodlama kuralları

- **Controller -> Service -> Repository:** her konu için `Application/<Konu>/<Konu>Service` ve `<Konu>Dtolari.cs` (istek record'ları `...Istegi`, çıktılar `...Dto`). Yeni iş, ilgili servise metot olarak eklenir; MediatR, komut/handler klasörleri ve servis arayüzü yok. Servis `UygulamaEkle()`'ye kaydedilir. Klasörler ad alanını belirler. Olmayan özellik için boş dosya ya da arayüz açma. Stil `.editorconfig`'de: `namespace X;`, using'ler namespace dışında ve sıralı. Web view'larının ortak using'leri `_ViewImports.cshtml`'de.
- **İsimler Türkçe** (alan terimleri): `Siparis`, `MusteriAdi`, `SiparisService` (kalıp ekleri `Service`, `Repository`, `Dto` İngilizce). Asenkron metotlar `...Async` ile biter ve `CancellationToken ct = default` alır.
- **Kurallar Domain'de:** `Siparis` constructor'ı geçersiz nesneyi reddeder, durum yalnızca `Ode()` ve `IptalEt()` ile değişir (`private set`). Hata `DomainHatasi` fırlatır. Silme kuralı `SilinmeyiDogrula()`: ödenmiş ve iptal edilmiş sipariş silinir, `Yeni` silinmez (Web: `POST /Siparisler/Sil/{id}`, Api: `DELETE /api/siparisler/{id}`).
- **Hata eşlemesi:** `DomainHatasi` -> Api'de 400, Web'de formun üstünde mesaj. `DbUpdateConcurrencyException` (xmin) -> Api'de 409, Web'de uyarı. Api'deki tüm hatalar (doğrulama, 404, 500 dahil) `ProblemDetails` (`application/problem+json`) biçiminde döner; `Middleware/HataYakalayici` `IProblemDetailsService` kullanır (`YetkiHatasi` -> 403).
- **Api sözleşmesi:** controller'lar `Siparis` döndürmez, `SiparisDto` döndürür; oluşturma isteği `SiparisOlusturIstegi`'dir. İş kuralları Domain'de. Her action `ProducesResponseType` ile olası kodlarını bildirir.
- **Api adresleri (Development):** `/scalar` (test arayüzü), `/openapi/v1.json`, `/health`. Üretimde OpenAPI/Scalar kapalı. Örnek istekler `SiparisLab.Api.http` dosyasında.
- **Kimlik ve yetki:** Identity tabloları siparişlerle aynı veritabanında. Roller `Admin`, `Personel`, `Musteri` (`Roller` sınıfı). Admin hesabı (`admin@siparislab.local`) tohum verisiyle şifresiz gelir, şifreyi `KimlikTohumlayici` açılışta `Admin:Sifre`'den verir. Şifre kuralları `KimlikSecenekleri`'nde (Web ve Api ortak).
- **Yetki kuralları servislerde, controller'da değil:** servisler `IAktifKullanici` alır (yalnızca "kim" bilgisi). Müşteri yalnızca kendi siparişini görür/öder/iptal eder (`SiparisService.KendiSiparisiniBulAsync`); başkasının siparişi `null`/`false` döner (Api 404, sızıntı yok). Silme yalnızca admin: `YetkiHatasi` -> Api 403, Web'de mesaj. Controller'daki `[Authorize]` kapıdaki ilk kontroldür; Web'de düğme gizlemek kolaylıktır, koruma değildir.
- **Personel ve izin:** departman/personel ekleme, izin onay ve reddi yalnızca admin (`YetkiKontrolu.AdminOlmali`). İzin isteyen formdan değil oturumdan belirlenir (personel kaydı yoksa `YetkiHatasi`). Reddedilmemiş izinle çakışan talep açılmaz; yalnızca `Bekliyor` talep sonuçlandırılır. Personel hesabını `IKullaniciHesaplari` açar; personel kaydı yazılamazsa hesap geri silinir. Personel rolü sipariş tarafında ek yetki vermez.
- **Cookie (Web) ve JWT (Api):** Web `AddIdentity` + cookie `SiparisLab.Oturum`; Api `AddIdentityCore` + JwtBearer (`MapInboundClaims = false`, claim'ler `sub`, `email`, `role`, `ad_soyad`). `AktifKullanici` ikisini de okur. Sipariş açarken müşteri adı `ad_soyad` claim'inden gelir, istekte yoktur.
- **Outbox:** servisler RabbitMQ'ya doğrudan yayınlamaz. Varlıklar olay üretir (`SiparisOlusturuldu`, `IzinSonuclandi`), `SiparisDbContext.SaveChanges` her olayı aynı kayıtta `OutboxMesaji` olarak yazar (`Tur` = sınıf adı; boşsa eski sipariş mesajı). Tek kuyruk vardır; `BildirimWorker` mesajın `type` etiketine göre `OlayBildirimService` metodunu seçer. **Yeni olay eklerken** `BildirimWorker`'daki `switch`'e de ekle, yoksa mesaj hata kuyruğuna gider; olay sınıfının adını değiştirmek bekleyen mesajları bozar. Gönderim Worker'da (`OutboxWorker` -> `OutboxGonderimi`), tekrar deneme ve idempotency `OlayBildirimService`'te (anahtar `mesajKimligi:bildirim`). Api/Web `AltyapiEkle` + `UygulamaEkle`, Worker `MesajlasmaEkle` + `MesajIslemeEkle`, Web ayrıca `SohbetEkle` + `SohbetAltyapisiEkle`.
- Web: durum değiştiren işlemler `POST` + anti-forgery, sonra yönlendirme (PRG). Kültür `tr-TR`.

## Sohbet asistanı

- Zincir: Web `SohbetController` -> `SohbetService` -> `LangflowSohbetAsistani` -> Langflow -> LiteLLM -> Ollama (bilgisayarda, Docker dışında). Hafıza MongoDB'de (`MongoSohbetHafizasi`).
- `session_id` sunucuda `IAktifKullanici.Id`'den verilir; tarayıcıdan **alınmaz** (başkasının geçmişi okunmasın). Botun cevabı ekrana `textContent` ile yazılır.
- Sipariş bilgisi bota yalnızca `SiparisService.ListeleAsync` üzerinden gider (yetki kuralı tek yerde). Sayma ve toplama .NET'te yapılır. Bilgi `tweaks` ile "Mongo Hafiza Oku" bileşeninin `bilgi` alanına yazılır: bileşenin adı ya da alanı değişirse `LangflowSohbetAsistani` de değişmeli. `SohbetService` yalnızca `SohbetEkle()`'de kayıtlıdır (Api'de asistan yok).
- Hafıza: kısa süreli (son 10 mesaj) Langflow'da, uzun süreli notlar .NET'te. Notlar otomatiktir: model cevabın sonuna `[[HAFIZA: ...]]` ekler, `SohbetService` ayıklayıp kaydeder; kullanıcı "Hafızam" panelinden (`/Sohbet/Notlar`, `NotSil`, `Temizle`) görür ve siler. MongoDB hataları `HafizaErisimHatasi`'na çevrilir. `unut`, Langflow'un yazdığı `mesajlar.session_id` alanına göre siler: o alanın adı değişirse `MongoSohbetHafizasi` de değişmeli.
- Web sırları: `Langflow:AkisId`, `Langflow:ApiAnahtari`, `Mongo:Sifre` (`appsettings.Development.json`).
- Tuzaklar: `LANGFLOW_SECRET_KEY` hex değil url-safe base64 (44 karakter) olmalı; Langflow'un `litellm`'e istek atabilmesi için `LANGFLOW_SSRF_ALLOWED_HOSTS` gerekir; anahtar `.env`'deki `LITELLM_VIRTUAL_KEY`'den genel değişken olarak gelir (`LANGFLOW_VARIABLES_TO_GET_FROM_ENVIRONMENT`) ve `LANGFLOW_PROVIDER_CREDENTIAL_ALLOWED_HOSTS=http://litellm` olmadan Langflow göndermeyi reddeder; bu imajda hazır MongoDB hafıza bileşeni yoktur (iki özel bileşen kullanılır).
- Akış Langflow volume'unda yaşar; `langflow/siparis-asistani.json` yedeğidir. Akış değişince yedeği yenile ve commit'ten önce gizli alanların (OpenAI `api_key`, Mongo `sifre`) boş olduğunu doğrula: Langflow dışa aktarımı bunları dosyaya yazabilir.

## Skills

- Skill'ler `.claude/skills/<ad>/SKILL.md`; `.claude/settings.local.json` git'e girmez.
- `.claude/settings.json` (git'te, takım ayarı): izin verilen/yasak komutlar. `.env` ve `appsettings.*Local/Development.json` okunamaz; `docker compose down -v`, `git push --force`, `git reset --hard` yasaktır.
- `.claude/agents/kod-gozden-gecirici.md`: salt-okunur gözden geçirme alt ajanı (kod yazmaz).
- MCP sunucusu projeden kaldırıldı (#21); eski hali `71de402`.
- Skill'ler: `her-seyi-ac`, `yeni-ozellik`, `migration-ekle`, `surum-cikar`. `settings.json`'da `.cs` düzenlenince `dotnet format --verify-no-changes` çalıştıran bir PostToolUse hook'u var.

## Testler

- Yeni davranış için **önce test** (kırmızı), sonra kod (yeşil). Eski testleri yeniden yazma; kural bilerek değiştiyse güncelle ve nedenini PR'a yaz.
- Test adı Türkçe, alt çizgili, davranışı anlatır: `Olmayan_siparis_odenemez`, `EkleAsync_siparisi_veritabanina_yazar`.
- **Tüm testler saf unit testtir:** veritabanı, HTTP sunucusu ve Docker yok; bağımlılıklar Moq ile taklit edilir (`Application.Tests/Ortak/Sahte`, `tests/Ortak/SahteKullanici`). Veritabanı davranışı (xmin kilidi, filtre, outbox) otomatik test edilmez, elle denenir. Web controller testlerinde `TempData` elle verilir.

## Git ve GitHub

- **`main` korumalı** (ruleset `main-koruma`): doğrudan push yok, PR zorunlu, `Build ve test` yeşil olmalı, yalnızca **squash and merge**, onay sayısı 0 (tek kişilik proje).
- Dal adı küçük harf ve ASCII: `feat/...`, `fix/...`, `ci/...`, `cd/...`, `docs/...`. Bir dal bir iş. Birleşince sil.
- Commit mesajı Türkçe, önek ile: `feat:`, `fix:`, `test:`, `ci:`, `cd:`, `docs:`. Küçük ve anlamlı commit.
- Yalnızca **kendi, henüz PR'a girmemiş** dalında `--force-with-lease`. `main`'de ve ortak dalda asla.
- Hata yapılan commit'i geri almak için `git revert` (`--no-edit`), geçmiş yeniden yazma değil.
- Uzak depo (remote) adı `origin`; GitHub'daki depo adı `SiparisLab-` (sonda tire var).

## Dokümantasyon ve sürümler

Her iş bitince Claude dokümanları günceller, kullanıcıya hangi dosyaya ne yazdığını söyler ve git komutlarını verir; commit'i kullanıcı atar.

| Dosya | Ne yazılır | Ne zaman |
| --- | --- | --- |
| `CHANGELOG.md` | **Ne değişti** (kullanıcının gözünden): Eklendi / Değişti / Düzeltildi / Kaldırıldı, PR numarasıyla | Her PR'da `[Yayınlanmadı]` altına; sürüm çıkınca o başlık `[x.y.z] - tarih` olur |
| `README.md` | **Nasıl kullanılır**: kurulum, adresler, Api tablosu, mimari | Kullanım ya da adres değiştiğinde |
| `CLAUDE.md` | **Claude için kurallar**: mimari kurallar, kodlama kuralları, tuzaklar | Yeni bir kural ya da tuzak çıktığında |
| PR açıklaması | **Neden** böyle yapıldı, kural değiştiyse nedeni | Her PR'da (dosya değil, GitHub'da) |

Sürüm: SemVer (yeni özellik -> MINOR, düzeltme -> PATCH, Api'yi bozan değişiklik -> 1.0 öncesinde MINOR, sonrasında MAJOR). Sürüm etiketi `vX.Y.Z` (`git tag`), birleşmiş `main` commit'ine konur.

## CI/CD

- `.github/workflows/ci.yml`: PR ve `main`'e push'ta NuGet önbelleği, restore, biçim kontrolü, build, test + kapsam (iş özetinde ve `kapsam-raporu` çıktısında). Push'tan önce `dotnet format SiparisLab.sln` çalıştır.
- `.github/workflows/codeql.yml`: C# güvenlik taraması (PR, main, haftalık). `.github/workflows/release.yml`: `vX.Y.Z` etiketinde GitHub sürümü + sürüm etiketli imajlar. `.github/dependabot.yml`: haftalık paket/eylem/imaj PR'ları. `.github/CODEOWNERS`, `ISSUE_TEMPLATE/`.
- `scripts/`: `mongo-yedek.sh`, `postgres-yedek.sh`, `hata-kuyrugunu-bosalt.md` (DLQ okuma ve yeniden oynatma). `langflow/akisi-aktar.sh`, `langflow/SURUM.md`.
- LiteLLM `config.yaml`: ana model + yedek model (`siparis-asistani-yedek`, önce `ollama pull llama3.1:8b`), `router_settings` ile yeniden deneme, cooldown ve fallback, zaman aşımı.
- Compose: tüm portlar yalnızca `127.0.0.1`'e açık, servislerde bellek sınırı, litellm/api/web healthcheck'i var.
- `.github/workflows/docker.yml`: PR'da Api, Worker, Web ve migration imajlarını derler ve uygulama imajlarını bir kez çalıştırıp çalışma zamanı eksiği arar; `main`'de `ghcr.io/<sahip>/siparislab-api|worker|web|migration` olarak `latest` ve `sha-...` etiketleriyle yayınlar (`GITHUB_TOKEN`, `packages: write`).
- İş akışlarında `permissions` en az yetkiyle tutulur, eylemler sürüm etiketiyle sabitlenir.

## Bilinen tuzaklar

- Infrastructure `Microsoft.AspNetCore.App` istediği için Worker imajı da `aspnet` tabanlı olmalı. İmajın derlenmesi açıldığı anlamına gelmez.
- Uygulama konteynerleri compose'da `uygulama` profilindedir; compose dosyasının tamamı yorumlandığı için o değişkenlerde `:?` kullanılmaz (altyapıyı da engellerdi).
- `.env` içinde `$` geçen değer `$$` yazılır.
- Konteynerin içindeki `localhost` konteynerin kendisidir; bilgisayardaki servisler için `host.docker.internal`.
- Visual Studio'nun **Container (Dockerfile)** profili `user-secrets` ve `.env.api` kullanmaz; şifre boş kalır ve RabbitMQ `ACCESS_REFUSED` verir. Normal çalıştırma için `http` profili.
- Bir RabbitMQ kuyruğunun ayarını (arguments, dead-letter) değiştirirsen `PRECONDITION_FAILED` alırsın: kuyruğu panelden sil, uygulama yeniden kursun.
- Bir migration'ı `dotnet ef ... --no-build` ile uygularken Api'nin `bin`'i eskiyse "PendingModelChangesWarning" alırsın: önce Api'yi derle.
- `HasData` (tohum verisi) değerleri sabit olmalı (`KimlikTohumlari`); `Guid.NewGuid()` ya da `DateTime.Now` yazılırsa her migration'da sahte bir UPDATE üretilir.
- Windows'ta Git Bash'ten `curl` ile Türkçe karakter (ş, ğ) gönderirken karakter `s`'ye dönebilir; bu uygulamanın değil komut satırının sorunu.
- `xmin` migration'ı `AddColumn` içerir ama Npgsql sistem sütununu SQL'e yazmaz; tabloda değişiklik olmaz.
- Docker Desktop kapalıyken `docker` komutları "cannot find the file specified" der.
- **Claude Desktop paketli (MSIX) bir uygulamadır:** Claude'un içinden `%APPDATA%`'ya yazılanlar (ör. `dotnet user-secrets set`) Claude'a özel bir kopyaya gider, kullanıcının Visual Studio'su ve terminali görmez (belirti: boş şifre, RabbitMQ `ACCESS_REFUSED`). Bu yüzden sırlar proje klasöründeki yok sayılan dosyalarda tutulur (`appsettings.Development.json`: Api ve Web, `appsettings.Local.json`: Worker).

## Bilinen sınırlar

Teslim en az bir kez (iş yapılıp işaretlenmeden çökülürse tekrarlanır), hafıza notlarında önem sıralaması ve sohbet geçmişi özetleme yok, veritabanı davranışı (xmin, outbox, temizlik, Mongo notları) otomatik testte değil (testler yalnızca unit), RabbitMQ kullanıcısı `guest`, Worker için healthcheck yok, aynı anda gönderilen iki çakışan izin talebi ikisi de kaydedilebilir (kontrol veritabanı kısıtı değil), departman ve personel düzenlenemez ya da silinemez, sohbet özeti listeyi sayfasız çeker, otomatik dağıtım (sunucuya deploy) yok, yalnızca imaj yayını var. MassTransit denenmedi (rehber dokümanda Özellik 9-11).
