# Ders 01: Sohbet hafızası (PR #13)

## Sorun
Dil modeli hiçbir şeyi hatırlamaz; her istekte ne gönderirsek yalnızca onu bilir. Langflow son 10 mesajı ekliyordu (kısa süreli). 11. mesajdan eskisi kayboluyordu.

## Çözüm
Kullanıcının `hatırla: ...` dediği notlar MongoDB'de saklanır ve her soruda modele eklenir. `unut` notları ve sohbet geçmişini siler.

## Dosyalar

| Dosya | Ne için |
| --- | --- |
| `Application/Arayuzler/ISohbetHafizasi.cs` | Hafızadan istenen işler (sözleşme) |
| `Application/Arayuzler/HafizaErisimHatasi.cs` | MongoDB hata türleri üst katmana sızmasın |
| `Application/Servisler/HafizaliSohbetAsistani.cs` | Komutlar ve notların modele eklenmesi (decorator) |
| `Infrastructure/Sohbet/MongoAyarlari.cs` | Bağlantı ayarları |
| `Infrastructure/Sohbet/MongoSohbetHafizasi.cs` | MongoDB'ye yazma, okuma, silme |
| `Infrastructure/Sohbet/SohbetServisleri.cs` | Hangi arayüze hangi sınıfın verileceği |
| `Web/Program.cs`, `SohbetController.cs`, `appsettings.json`, `_Sohbet.cshtml` | Ayar okuma, hata yakalama, ipucu |
| `tests/.../HafizaliSohbetAsistaniTests.cs` | Davranış testleri (MongoDB gerekmez) |

## Neden böyle
- **Decorator:** var olan sohbet sınıfları değişmeden yeni davranış eklendi.
- **Komutla kayıt:** neyin saklanacağı küçük modelin yorumuna bırakılmadı.
- **tr-TR karşılaştırma:** "HATIRLA" ile "hatırla" ancak Türkçe kuralla eşleşir.
- **5 saniyelik bağlantı sınırı:** MongoDB kapalıyken kullanıcı 30 saniye beklemesin.

## Çıkan hatalar
- Uygulamalar açıkken `dotnet test` DLL'leri kopyalayamadı (`MSB3026`/`MSB3021`). Çözüm: testten önce uygulamayı durdurmak.

## Sınırlar
Otomatik özetleme ve anlamsal arama yok. Modele en yeni 20 not gider; sınır dolunca en eski not silinir ve kullanıcıya söylenir, 365 günden eski notları MongoDB TTL index ile kendisi siler.

## Deneme
Web'de sohbet kutusuna `hatırla: adresim Kadıköy`, sonra `adresim neresi?`. `unut` kalıcı olarak siler.
