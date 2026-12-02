# Değişiklik günlüğü

Bu projedeki önemli değişiklikler bu dosyada tutulur. Biçim [Keep a Changelog](https://keepachangelog.com/tr-TR/1.1.0/), sürüm numaraları [Anlamsal Sürümleme](https://semver.org/lang/tr/) kuralına uyar:

- **MAJOR** (1.0.0 -> 2.0.0): geriye uyumsuz değişiklik (ör. Api yanıt biçimi değişti, istemciler bozulur).
- **MINOR** (0.4.0 -> 0.5.0): yeni özellik, eskiler çalışmaya devam eder.
- **PATCH** (0.3.0 -> 0.3.1): hata düzeltmesi.

Proje henüz 1.0'a ulaşmadı; 0.x sürümlerinde Api sözleşmesi değişebilir.

Başlıklar: **Eklendi** (yeni özellik), **Değişti** (var olan davranış değişti), **Düzeltildi** (hata düzeltmesi), **Kaldırıldı**.

## [Yayınlanmadı]

Bir sonraki sürüme girecek, `main`'e birleşmiş ama henüz sürüm numarası almamış değişiklikler buraya yazılır.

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
