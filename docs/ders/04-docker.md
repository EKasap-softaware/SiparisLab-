# Ders 04: Docker'ın tamamlanması

## Sorun
Yalnızca altyapı konteynerdeydi; Web'in imajı yoktu. CI imajları sadece derliyordu ve Worker imajının hiç açılmadığı fark edilmemişti.

## Kavramlar
- **İmaj:** uygulama ve ihtiyaç duyduğu her şeyin paketi. **Konteyner:** imajın çalışan hali.
- **Çok aşamalı derleme:** SDK'lı büyük imajda derle, küçük çalışma imajına yalnızca çıktıyı koy.
- **Compose profili:** servis grubunu yalnızca istenince başlatmak.
- **Migration bundle:** veritabanı şemasını güncelleyen tek dosya; uygulamadan ayrı bir iş.
- **İmaj özeti (digest):** etiket kayabilir, özet hep aynı imajdır.

## Dosyalar

| Dosya | Ne için |
| --- | --- |
| `src/SiparisLab.Web/Dockerfile` | Web imajı |
| `src/SiparisLab.Infrastructure/Dockerfile.migration` | Migration bundle imajı |
| `src/SiparisLab.Worker/Dockerfile` | Çalışma imajı `aspnet` oldu |
| `docker-compose.yml` | `uygulama` profili: migration, api, web, worker; LiteLLM özetle sabit |
| `.env.example` | Yeni değişkenler |
| `.github/workflows/docker.yml` | Web ve migration imajları, "imaj açılıyor mu" adımı |

## Neden böyle
- Başlangıç sırası: `db` sağlıklı -> migration başarıyla biter -> uygulamalar başlar.
- Uygulama portları 8081 ve 8082: Visual Studio'daki 5213 ve 5270 ile çakışmaz.
- Konteynerler birbirine servis adıyla ulaşır (`db`, `rabbitmq`, `mongo`, `langflow`).

## Çıkan hatalar
- Worker imajı: `You must install or update .NET ... Microsoft.AspNetCore.App`. Sebep: `runtime` imajı. Çözüm: `aspnet` imajı ve CI'da açılış kontrolü.

## Deneme
`docker compose --profile uygulama up -d --build`, `http://localhost:8081/health`, `http://localhost:8082`.

3 Aralık 2026'da denendi: migration çıkış kodu 0, Api ve Web 200, sipariş 201, Worker e-posta işleyicisi 1 kez, konteynerdeki Web'den sohbet cevap verdi.

## Sınırlar
Web'in cookie anahtarları konteyner yeniden oluşunca değişir (oturumlar düşer). HTTPS ve gerçek sunucuya dağıtım yok.
