# Ders 02: MCP sunucusu ve Skills

> **Not (güncel durum):** MCP sunucusu (`src/SiparisLab.Mcp`) ve `.mcp.json`, Controller-Service-Repository
> yeniden düzenlemesiyle (#21) projeden **kaldırıldı**. Bu ders kavramı öğretmek için duruyor; kodun son hali
> `71de402` commit'indedir (`git show 71de402 --stat`). Skills bölümü hâlâ geçerlidir.

## Sorun
Yapay zekâ kodu okuyabiliyordu ama çalışan sisteme "kaç siparişim var?" diye soramıyordu. Tekrar eden işlerin tarifi de her seferinde yeniden anlatılıyordu.

## Kavramlar
- **MCP (Model Context Protocol):** yapay zekâ istemcisinin dış araçları çağırma kuralı. Sunucu araçları listeler, istemci çağırır.
- **stdio:** istemci sunucuyu kendi başlatır; mesajlar standart giriş ve çıkıştan JSON satırları olarak akar.
- **Skill:** `.claude/skills/<ad>/SKILL.md` içindeki iş tarifi.

## Dosyalar

| Dosya | Ne için |
| --- | --- |
| `src/SiparisLab.Mcp/Program.cs` | Sunucuyu kurar, logları stderr'e yollar |
| `Mcp/Istemci/McpAyarlari.cs` | Adres ve giriş bilgisi (ortam değişkenleri) |
| `Mcp/Istemci/SiparisBilgisi.cs` | Api cevabının istemci tarafındaki şekli |
| `Mcp/Istemci/SiparisApiIstemcisi.cs` | Giriş, token saklama, 401'de yenileme, sipariş okuma |
| `Mcp/Araclar/SiparisAraclari.cs` | `siparisleri_listele`, `siparis_ozeti` |
| `.mcp.json` | Claude Code'a sunucunun nasıl başlatılacağını söyler |
| `.claude/skills/` | `yeni-ozellik`, `her-seyi-ac` |
| `tests/.../Mcp/` | `SahteApi` ile istemci ve araç testleri |

## Neden böyle
- **Veritabanına değil Api'ye bağlanır:** yetki kuralları aynen geçerli kalır, MCP'ye veritabanı şifresi gerekmez.
- **Yalnızca okuma:** model sipariş açamaz, ödeyemez, silemez.
- **Durum filtresi sabit listeden:** modelden gelen metin adrese olduğu gibi eklenmez.
- **Sayma ve toplama kodda:** model hesap hatası yapmasın.
- **Şifre ortam değişkeninde:** `.mcp.json` git'e girer, içinde sır olamaz.

## Çıkan hatalar
- `dotnet add package Microsoft.Extensions.Hosting` .NET 11 sürümünü ekledi ve "net9.0 desteklenmiyor" uyarıları çıktı. Çözüm: `--version 9.0.20`.
- Deneme betiği Türkçe karakteri Windows konsoluna yazarken `UnicodeEncodeError` verdi (betiğin sorunu). Çözüm: çıktı kodlamasını UTF-8 yapmak.

## Testler neyi kanıtlıyor
Token'ın bir kez alınıp kullanıldığını, 401'de yenilendiğini, giriş bilgisi yokken istek atılmadığını, hata mesajında şifre geçmediğini ve özet hesaplarını.

## Deneme
1. `dotnet build`, ardından Api'yi çalıştır.
2. Terminalde `SIPARISLAB_EPOSTA` ve `SIPARISLAB_SIFRE` değişkenlerini tanımla (en az yetki için müşteri hesabı).
3. Aynı terminalden Claude Code'u aç, `.mcp.json` sunucusunu onayla, `/mcp` ile bağlantıya bak ve "siparişlerimin özetini ver" de.
