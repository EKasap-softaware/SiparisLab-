# Değişiklik günlüğü

Bu projedeki önemli değişiklikler bu dosyada tutulur. Biçim [Keep a Changelog](https://keepachangelog.com/tr-TR/1.1.0/), sürüm numaraları [Anlamsal Sürümleme](https://semver.org/lang/tr/) kuralına uyar:

- **MAJOR** (1.0.0 -> 2.0.0): geriye uyumsuz değişiklik (ör. Api yanıt biçimi değişti, istemciler bozulur).
- **MINOR** (0.4.0 -> 0.5.0): yeni özellik, eskiler çalışmaya devam eder.
- **PATCH** (0.3.0 -> 0.3.1): hata düzeltmesi.

Proje henüz 1.0'a ulaşmadı; 0.x sürümlerinde Api sözleşmesi değişebilir.

Başlıklar: **Eklendi** (yeni özellik), **Değişti** (var olan davranış değişti), **Düzeltildi** (hata düzeltmesi), **Kaldırıldı**.

## [Yayınlanmadı]

### Eklendi
- Worker açılışta RabbitMQ kapalıysa 5 saniyede bir yeniden dener; `TemizlikWorker` 30 günden eski gönderilmiş outbox ve işlenen mesaj kayıtlarını günde bir siler; hafıza notları 365 gün sonra silinir (TTL index, indeksler bir kez kurulur) ve 20 not sınırında en eski not silinince kullanıcıya söylenir.
- `RabbitMqOlayYayinlayici` kanalı yeniden kurarken eski bağlantıyı kapatır; `migration-ekle` ve `surum-cikar` skill'leri; `.cs` düzenlenince biçim kontrolü hook'u.
- Eksik tamamlama turu: LiteLLM yedek model + `router_settings` (yeniden deneme, cooldown, fallback, zaman aşımı); compose'da healthcheck (litellm, api, web), bellek sınırı ve portların yalnızca `127.0.0.1`'e açılması; CI'da NuGet önbelleği ve kod kapsamı; CodeQL, sürüm (`release.yml`), Dependabot, CODEOWNERS ve issue şablonları; `.claude/settings.json` ve `kod-gozden-gecirici` alt ajanı; Mongo/Postgres yedek betikleri, hata kuyruğu rehberi, Langflow içe aktarma betiği ve sürüm günlüğü.
- LiteLLM yönetim paneli (`/ui`) için ayrı `litellm` veritabanı; Langflow, LiteLLM'e master key yerine `.env`'deki `LITELLM_VIRTUAL_KEY` sanal anahtarıyla bağlanır.
- Panel: ana sayfada sipariş, ciro, bekleyen izin, personel kartları, 6 aylık ciro grafiği ve son siparişler (`OzetService`).
- Denetim kaydı: siparis, personel, departman ve izin değişiklikleri (kim, ne zaman, neyi) `SiparisDbContext` tarafından otomatik `denetim_kayitlari` tablosuna yazılır; yönetici `/Denetim` sayfasından okur (migration `DenetimKaydi`).
- Sohbet hafızası otomatik oldu; "Hafızam" panelinde notlar listelenir, tek tek ya da hepsi silinir.
- Testlerin hepsi saf unit test oldu: `Api.IntegrationTests`, bellek içi veritabanı ve PostgreSQL testleri kaldırıldı.
- Şirket yönetimi: departman ve personel kayıtları, personelin izin talebi, yöneticinin onayı ya da reddi; sonuç personele site içi bildirim olarak gider. Yeni `Personel` rolü (hesabı yönetici açar). Web'de "Departmanlar", "Personel", "İzin talepleri" / "İzinlerim" sayfaları; Api'de `/api/departmanlar`, `/api/personeller`, `/api/izinler`. Migration `PersonelYonetimi` (`dotnet ef database update` gerekir; Api, Web ve Worker birlikte güncellenmeli).
- Site içi bildirim: sipariş açılınca Worker bildirim yazar, Web'de "Bildirimlerim" sayfasında görünür.

### Değişti
- Application katmanı sadeleşti: komut/sorgu ve handler klasörleri yerine konu başına tek servis (`SiparisService`, `DepartmanService`, `PersonelService`, `IzinService`, `BildirimService`, `OlayBildirimService`); yol `Controller -> Service -> Repository`. Yetki kuralı servislere taşındı, `Kimlik` ad alanı klasörle eşitlendi, kullanılmayan paket kaldırıldı, Web ve MCP testleri kendi projelerine ayrıldı. Api adresleri ve yanıtları değişmedi. `bildirimler.MusteriId` sütunu `AliciId` oldu (migration `BildirimAliciId`, `dotnet ef database update` gerekir).
- Kod yapısı yeniden düzenlendi: katman bağımlılığı `Api/Web/Worker -> Infrastructure -> Application -> Domain` oldu; her use case kendi komut/sorgu klasöründe handler'a ayrıldı, repository ve arayüzler `Application/Interfaces`'da, sipariş olayı Domain'den üretiliyor. Testler dört projeye bölündü, `Application.Tests` ve yeni `Api.Tests` saf unit test yapıldı, Api uç nokta testleri eklendi, ortak proje ayarları `Directory.Build.props`'a taşındı. Api adresleri, yanıtları ve veritabanı şeması değişmedi.
- Worker'daki e-posta simülasyonu kaldırıldı.

Bir sonraki sürüme girecek, `main`'e birleşmiş ama henüz sürüm numarası almamış değişiklikler buraya yazılır.

### Eklendi
- Sayfalama: Web sipariş listesi 10'ar kayıt gösterir; Api'de isteğe bağlı `sayfa` ve `boyut` parametreleri, toplam `X-Toplam-Kayit` başlığında. Parametresiz istek eskisi gibi tümünü döner.
- Kalite: CI'da biçim kontrolü, gerçek PostgreSQL entegrasyon testleri, Web controller ve Langflow yedeği testleri, PR şablonu.
- Docker: Web ve migration (EF bundle) imajları; `docker compose --profile uygulama` ile Api (8081), Web (8082) ve Worker konteynerde. CI dört imajı derler ve uygulama imajlarının açıldığını kontrol eder. LiteLLM imajı özetle sabitlendi.
- Güvenilir mesajlaşma: outbox (`outbox_mesajlari`), idempotent tüketici (`islenen_mesajlar`), işleyicide 3 deneme, RabbitMQ yayın onayı. Migration `OutboxVeIdempotency`. **Worker artık `ConnectionStrings:Siparis` ister**; Api ve Web RabbitMQ'ya bağlanmaz, olaylar ancak Worker çalışırken gider.
- Proje skill'leri (`.claude/skills/yeni-ozellik`, `her-seyi-ac`) ve ders notları (`docs/ders/`).
- Sohbet asistanında uzun süreli hafıza: notlar otomatik çıkarılır, MongoDB'de saklanır ve sonraki sorularda modele verilir; "Hafızam" paneli notları gösterir ve siler. .NET MongoDB'ye `MongoDB.Driver` ile bağlanır (`ISohbetHafizasi`, `MongoSohbetHafizasi`, `HafizaliSohbetAsistani`). Web'e `Mongo:Sifre` ayarı gerekir.
- Sohbet asistanı: Web'de giriş yapan kullanıcıya sağ altta sohbet kutusu (`POST /Sohbet/Sor`, anti-forgery korumalı, mesaj en fazla 500 karakter). `ISohbetAsistani` arayüzü Application'da, Langflow istemcisi `Infrastructure/Sohbet`'te. Sohbet geçmişi kullanıcıya göre ayrılır.
- Sohbet asistanı siparişleri biliyor: soran kişinin siparişlerinden adet/toplam özeti ve en yeni 20 sipariş her soruyla akışa gönderilir (müşteri yalnızca kendininkini, yönetici hepsini). Özet sohbet geçmişine yazılmaz. Akıştaki "Mongo Hafiza Oku" bileşenine "Ek Bilgi" alanı eklendi; eski akış yedekten yeniden içe aktarılmalı.
- Langflow akışının şifresiz yedeği: `langflow/siparis-asistani.json` (özel Mongo hafıza bileşenlerinin kodu dahil).
- `docker-compose.yml`: LiteLLM (`litellm/config.yaml`, Ollama `qwen3-vl:4b-instruct`), MongoDB ve Langflow 1.13.5 servisleri.
- Giriş/çıkış: ASP.NET Core Identity ile kullanıcı ve rol tabloları (`AspNetUsers`, `AspNetRoles`...) aynı PostgreSQL veritabanında. Roller `Admin` ve `Musteri`.
- Web: `/Hesap/Kayit`, `/Hesap/Giris`, `/Hesap/Cikis` (POST), `/Hesap/ErisimYok`. Oturum `SiparisLab.Oturum` cookie'sinde. Menüde giriş yapan kişinin adı, yöneticiyse "Yönetici" rozeti. Kayıt olan herkes `Musteri` olur.
- Api: `POST /api/hesap/giris` JWT döndürür, `GET /api/hesap/ben` token'ın sahibini döndürür. Scalar'da token yapıştırma alanı. Api test ekranına giriş kutusu.
- Siparişin sahibi (`MusteriId`): müşteri yalnızca kendi siparişlerini görür, öder ve iptal eder; başkasının siparişi 404 döner. Yönetici hepsini görür.
- Şifre kuralları (en az 8 karakter, rakam, büyük ve küçük harf) ve 5 hatalı denemede 5 dakika hesap kilidi; Web ve Api'de ortak. Identity hata mesajları Türkçe.
- Tohum verisi: ilk kurulumda `admin@siparislab.local` yönetici hesabı gelir. Şifresi git'te değil, açılışta `Admin:Sifre` ayarından verilir.
- Migration `KimlikVeSahiplik`: var olan siparişler yönetici hesabına atanır.
- Yetki hatası (`YetkiHatasi`): Api'de 403 ProblemDetails, Web'de liste üstünde mesaj.

### Kaldırıldı
- MCP sunucusu (`SiparisLab.Mcp`, `SiparisLab.Mcp.Tests`, `.mcp.json`): uygulamanın ihtiyacı yoktu, yalnızca Claude Code'a iki salt okunur araç sunuyordu. Hazır MCP sunucuları doğrudan Claude Code'a bağlanabilir.

### Düzeltildi
- Worker Docker imajı hiç açılmıyordu ("You must install or update .NET"): çalışma imajı `aspnet:9.0` oldu.

### Değişti
- **Bütün sipariş uçları artık giriş ister.** Web'de giriş yapmayan kişi `/Hesap/Giris`'e yönlendirilir; Api token'sız isteğe 401 döner.
- **Sipariş silme yalnızca yöneticinin.** Müşteri silmeye çalışırsa 403.
- **Api `POST /api/siparisler` isteğinde `musteriAdi` yok, yalnızca `tutar` var.** Müşteri adı giriş yapan hesaptan gelir; kimse başkası adına sipariş açamaz. Web formundaki müşteri adı alanı da kaldırıldı.
- Api test ekranındaki (`wwwroot/index.html`) JavaScript sözdizimi hatası düzeltildi; sayfa yeniden çalışıyor.
- Kod düzeni: projelerin içindeki dosyalar türüne göre klasörlere ayrıldı (`Application/Arayuzler`, `Servisler`, `Olaylar`, `Yetki`; `Infrastructure/Veritabani`, `Mesajlasma`; `Api/Sozlesmeler`, `HataIsleyiciler`; `Worker/Isleyiciler`; testler `Domain`, `Application`, `Infrastructure`, `Api`, `Ortak`). Namespace'ler klasörle aynı. Tüm dosyalar `namespace X;` biçiminde, using'ler sıralı, eskiyen dosya yolu yorumları kaldırıldı. Kod stili kuralları `.editorconfig`'de. Davranış değişmedi.

## [0.4.0] - 2026-12-02

### Eklendi
- Sipariş silme. Ödenmiş ve iptal edilmiş sipariş silinebilir, `Yeni` sipariş silinemez. Kural Domain'de (`Siparis.SilinmeyiDogrula()`), iş `SiparisSilmeServisi`'nde. Web'de onaylı "Sil" düğmesi (`POST /Siparisler/Sil/{id}`), Api'de `DELETE /api/siparisler/{id}`. Silme de `xmin` ile eşzamanlılık kontrolünden geçer. (#5)
- Api belgesi: OpenAPI (`/openapi/v1.json`) ve Scalar test arayüzü (`/scalar`), yalnızca Development ortamında. (#6)
- Sağlık kontrolü ucu: `GET /health`. (#6)
- Api isteğinde biçim doğrulaması: `musteriAdi` zorunlu ve en fazla 200 karakter. Hatalı istek controller'a girmeden 400 döner. (#6)
- Api test ekranına (`wwwroot/index.html`) "Sil" düğmesi. (#6)
- VS Code'da "Api + Web + Worker" ile üç uygulamayı tek tuşla birlikte başlatma (`.vscode/launch.json`). (#6)

### Değişti
- **Api yanıtları artık Domain nesnesi değil, `SiparisYaniti` DTO'su.** JSON alan adları aynı kaldı. (#6)
- **Api hata gövdeleri standart `ProblemDetails` (RFC 9457, `application/problem+json`) biçiminde.** Eski `{ "hata": "..." }` yerine `{ "title", "status", "detail", "traceId" }` döner; iş kuralı mesajı `detail` alanında. Doğrulama, 404 ve 500 hataları da aynı biçimde. (#6)
- `SiparisLab.Api.http` dosyası şablondaki `weatherforecast` isteği yerine gerçek örnek istekleri içeriyor. (#6)

## [0.3.1] - 2026-12-02

### Düzeltildi
- Worker, RabbitMQ şifresini proje klasöründeki yok sayılan `appsettings.Local.json` dosyasından da okur. Claude Desktop paketli uygulama olduğu için `user-secrets` kullanıcının Visual Studio'suna ulaşmıyordu, bu da `ACCESS_REFUSED` hatasına yol açıyordu. (#4)

## [0.3.0] - 2026-12-02

### Eklendi
- MVC web arayüzü (`SiparisLab.Web`): sipariş listesi, duruma göre filtre, yeni sipariş formu, öde ve iptal düğmeleri. Api ile aynı Application servislerini kullanır. Anti-forgery, PRG, `tr-TR` kültürü. (#3)

## [0.2.0] - 2026-11-30

### Eklendi
- CI: GitHub Actions ile her PR'da ve `main`'e push'ta restore, build ve test (`ci.yml`). (#1)
- CD: Api ve Worker için Dockerfile'lar. `main`'de imajlar `ghcr.io`'ya `latest` ve `sha-...` etiketleriyle yayınlanır (`docker.yml`). (#2)

## [0.1.0] - 2026-11-30

İlk sürüm.

### Eklendi
- Katmanlı yapı: Domain, Application, Infrastructure, Api, Worker, Tests.
- Sipariş oluşturma (`POST /api/siparisler`), listeleme (duruma göre filtre) ve tek sipariş getirme.
- Sipariş ödeme ve iptal etme. Kurallar Domain'de: yalnızca `Yeni` sipariş ödenir ya da iptal edilir.
- PostgreSQL ve EF Core, migration'lar.
- "Sipariş oluşturuldu" olayı RabbitMQ'ya yayınlanır. Worker kuyruğu dinler ve işleyicileri (log, e-posta simülasyonu) çalıştırır.
- Mesaj güvenliği: durable kuyruk, manuel onay, işlenemeyen mesaj için dead-letter kuyruğu (`siparis-olaylari.hata`).
- Eşzamanlılık koruması: PostgreSQL `xmin`. Çakışma Api'de 409 döner.
- Sırlar repodan ayrıldı (`.env`, `user-secrets`).
- xUnit + Moq + EF InMemory testleri, README.

[Yayınlanmadı]: https://github.com/EKasap-softaware/SiparisLab-/compare/v0.4.0...HEAD
[0.4.0]: https://github.com/EKasap-softaware/SiparisLab-/compare/v0.3.1...v0.4.0
[0.3.1]: https://github.com/EKasap-softaware/SiparisLab-/compare/v0.3.0...v0.3.1
[0.3.0]: https://github.com/EKasap-softaware/SiparisLab-/compare/v0.2.0...v0.3.0
[0.2.0]: https://github.com/EKasap-softaware/SiparisLab-/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/EKasap-softaware/SiparisLab-/releases/tag/v0.1.0
