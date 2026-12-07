# Ders 03: Güvenilir mesajlaşma

## Sorun
1. Sipariş veritabanına yazılıp RabbitMQ kapalıysa olay kayboluyordu (iki ayrı sisteme yazma).
2. RabbitMQ bir mesajı iki kez teslim ederse e-posta iki kez gidiyordu.
3. Geçici bir hata mesajı doğrudan hata kuyruğuna atıyordu.
4. Yayıncı, sunucunun mesajı gerçekten alıp almadığını bilmiyordu.

## Kavramlar
- **Outbox:** gönderilecek mesajı önce veritabanındaki "giden kutusu"na, asıl veriyle aynı işlemde yazmak.
- **Idempotency:** aynı işi iki kez istemek bir kez yapmakla aynı sonucu verir.
- **Üstel bekleme:** denemeler arasında süreyi katlamak (1 sn, 2 sn).
- **Publisher confirm:** sunucunun "aldım" demesini beklemek.
- **Dead-letter kuyruğu:** işlenemeyen mesajın ayrıldığı kuyruk.

## Dosyalar

| Dosya | Ne için |
| --- | --- |
| `Application/Arayuzler/IOlayKutusu.cs` | Olayı kaydedilmek üzere koy |
| `Application/Arayuzler/IIslenenMesajKaydi.cs` | Bu iş yapıldı mı? |
| `Application/Arayuzler/ISiparisOlayYayinlayici.cs` | Mesaj kimliği eklendi |
| `Application/Servisler/SiparisServisi.cs` | Yayınlamak yerine kutuya koyar |
| `Application/Servisler/SiparisOlayIsleyicisi.cs` | İşleyicileri dağıtır; deneme ve idempotency |
| `Application/Servisler/YenidenDenemeAyarlari.cs` | Deneme sayısı ve bekleme |
| `Infrastructure/Veritabani/OutboxMesaji.cs`, `IslenenMesaj.cs`, `MesajlasmaConfiguration.cs` | İki yeni tablo |
| `Infrastructure/Mesajlasma/EfOlayKutusu.cs` | Kutunun EF karşılığı |
| `Infrastructure/Mesajlasma/OutboxGonderimi.cs` | Bekleyenleri gönderir ve işaretler |
| `Infrastructure/Mesajlasma/EfIslenenMesajKaydi.cs` | İşlenenleri hatırlar |
| `Infrastructure/Mesajlasma/RabbitMqOlayYayinlayici.cs` | Onaylı yayın, `MessageId`, `mandatory` |
| `Infrastructure/AltyapiServisleri.cs` | `AltyapiEkle` (Api/Web) ve `MesajIslemeEkle` (Worker) |
| `Worker/OutboxGondericiServisi.cs` | 2 saniyede bir kutuyu boşaltır |
| `Worker/SiparisOlayiTuketici.cs`, `Program.cs` | Mesaj başına DI kapsamı; veritabanı bağlantısı |
| Migration `OutboxVeIdempotency` | `outbox_mesajlari`, `islenen_mesajlar` |

## Neden böyle
- Outbox kaydı repository ile aynı `DbContext`'te olduğu için tek `SaveChanges` atomiktir.
- Bilerek değişen kural: `SiparisServisi` artık yayıncıyı tanımıyor. "Kayıt başarısızsa olay yayınlanmaz" testi bu yüzden kalktı; garanti artık tek işlemden geliyor.
- Anahtar işleyici başına: biri başarılı olup diğeri patlarsa başarılı olan tekrarlanmaz.
- Tek sunucu içi yeniden deneme basit tutuldu; MassTransit gibi bir kütüphane eklenmedi.

## Çıkan hatalar
- Visual Studio'da çalışan Web DLL'leri kilitledi (`MSB3021`). Çözüm: geçici kopyada derleme ve test.
- RabbitMQ yönetim API'si kuyruk sayısını gecikmeli gösterdi (0); `rabbitmqctl list_queues` 1 gösterdi.

## Deneme
1. `docker compose stop rabbitmq`, sipariş aç: istek başarılı olur, `outbox_mesajlari` satırının `GonderilmeTarihi` boştur.
2. `docker compose start rabbitmq`, Worker'ı çalıştır: olay gider, log ve e-posta işleyicisi çalışır.

3 Aralık 2026'da canlı denendi: RabbitMQ kapalıyken 201, açılınca tek e-posta, aynı mesaj tekrar gönderilince yine tek e-posta, bozuk mesaj hata kuyruğunda.

## Sınırlar
En az bir kez teslim; 30 günden eski kayıtları `TemizlikWorker` siler; hata kuyruğu elle inceleniyor.
