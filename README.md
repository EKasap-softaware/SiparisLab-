# SiparisLab: .NET + EF Core + Solution + Unit Test + RabbitMQ pratik projesi

Bu klasörde **sadece iskelet** var. Kod yok, Docker yok. Hepsini sen yazacaksın.

## Solution yapısı (hazır, derleniyor)

```
SiparisLab.sln
src/
  SiparisLab.Domain          -> Entity'ler, kurallar. Hiçbir şeye bağımlı değil
  SiparisLab.Application     -> Servisler, interface'ler (IPublisher, ISiparisRepository...). Domain'e bağımlı
  SiparisLab.Infrastructure  -> EF Core DbContext, repository, RabbitMQ gerçek kodu. Application'a bağımlı
  SiparisLab.Api             -> Web API (sipariş al). Application + Infrastructure
  SiparisLab.Worker          -> Kuyruğu dinleyen servis. Application + Infrastructure
tests/
  SiparisLab.Tests           -> xUnit + Moq. Domain + Application'ı test eder
```

Bağımlılık oku içe doğrudur: Domain en içte, Api/Worker en dışta. Domain asla Infrastructure'ı tanımaz.

Paketler eklendi: EF Core 9 + Npgsql (PostgreSQL), EF Design (Api'de), RabbitMQ.Client (Api, Worker), Moq (Tests).
Veritabanını değiştirmek istersen (SQLite, SQL Server) Infrastructure'daki paketi değiştirmen yeterli.

## Senin işin: Docker

PostgreSQL ve RabbitMQ'yu kendin ayağa kaldır (compose dosyasını sen yaz). Bağlantı bilgilerini `appsettings.json`'a koy, koda gömme.

## Görevler (sırayla)

### 1. Domain
- [ ] `Siparis` entity'si: Id, MusteriAdi, Tutar, Durum (enum: Yeni, Odendi, Iptal), OlusturmaTarihi
- [ ] Kurallar entity'nin içinde olsun: tutar 0 veya negatifse oluşturulamaz; `Iptal` olan sipariş ödenemez
- [ ] Metotlar: `Ode()`, `IptalEt()`

### 2. Unit Test (kodu yazmadan ÖNCE testi yaz, kırmızıyı gör, sonra yeşile çevir)
- [ ] Geçerli sipariş oluşur
- [ ] Negatif tutar hata fırlatır (`[Theory]` ile birden çok değer dene)
- [ ] İptal siparişi ödemek hata verir
- [ ] Application'daki `SiparisServisi` testi: repository ve publisher'ı **Moq** ile taklit et; sipariş kaydedilince `Publish` bir kez çağrıldı mı (`Verify`)?

### 3. Application
- [ ] `ISiparisRepository` (Ekle, IdIleGetir, Listele), `ISiparisOlayYayinlayici` interface'leri
- [ ] `SiparisServisi.SiparisOlusturAsync(...)`: siparişi kaydet, sonra `SiparisOlusturuldu` olayını yayınla

### 4. EF Core (Infrastructure)
- [ ] `SiparisDbContext` ve `Siparis` yapılandırması (`IEntityTypeConfiguration`, Tutar için `HasPrecision`)
- [ ] Repository'nin EF implementasyonu
- [ ] Migration: `dotnet ef migrations add Ilk -p src/SiparisLab.Infrastructure -s src/SiparisLab.Api` sonra `dotnet ef database update ...`
- [ ] Bir alan ekle (örn. `Not`), ikinci migration üret, SQL'ini oku
- [ ] Deneme: `AsNoTracking` ne zaman, `Include` ne işe yarar, N+1 nedir

### 5. RabbitMQ
- [ ] Infrastructure: `ISiparisOlayYayinlayici` için RabbitMQ implementasyonu (durable kuyruk, persistent mesaj)
- [ ] Worker: kuyruğu dinle, mesajı işle (örn. "e-posta gönderildi" diye logla), **manual ack**
- [ ] Worker kapalıyken sipariş ver, mesajlar birikiyor mu? Sonra Worker'ı aç
- [ ] Hatalı mesajda ne olur? Nack + dead-letter kuyruğu kur

### 6. Api
- [ ] DI kayıtları (`Program.cs`): DbContext, repository, servis, publisher
- [ ] `POST /api/siparisler`, `GET /api/siparisler`, `GET /api/siparisler/{id}`
- [ ] Worker'dan sipariş durumunu `Odendi` yapacak şekilde geri bildirim (ikinci kuyruk)

### 7. Bonus
- [ ] Entegrasyon testi: gerçek PostgreSQL yerine EF `InMemory` veya SQLite in-memory ile repository testi
- [ ] Aynı mesaj iki kez gelirse (idempotency) çift işlenmesin

## Komutlar

```powershell
dotnet build
dotnet test
dotnet run --project src/SiparisLab.Api
dotnet run --project src/SiparisLab.Worker
dotnet tool install --global dotnet-ef   # bir kez
```

Takılırsan bana sor; kodu yazmadan önce yönlendirme ve ipucu veririm.
