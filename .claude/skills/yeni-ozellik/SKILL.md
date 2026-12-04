---
name: yeni-ozellik
description: SiparisLab'e yeni bir davranış eklerken izlenen sıra (test önce, katmanlar, doküman, PR). "Yeni özellik ekle", "şu davranışı yap" gibi isteklerde kullan.
---

# Yeni özellik ekleme

1. `git status` ve `git log --oneline -3` ile durumu gör. `main`'den dal aç: `feat/<kisa-ascii-ad>`.
2. Kuralın yerini seç:
   - Sipariş kuralı -> `Domain`
   - Akış ve yetki -> `Application`'da yeni komut ya da sorgu klasörü (`...Komutu`/`...Sorgusu` + `...Handler`), `UygulamaEkle()`'ye kaydet
   - Dış sistem -> arayüz `Application/Soyutlamalar`, uygulaması `Infrastructure`
3. Testi yaz (Türkçe, alt çizgili ad), `dotnet test` ile **kırmızı** olduğunu gör.
4. En az kodla **yeşil** yap.
5. Uygulamayı çalıştırıp davranışı gerçekten dene. Denemediğine "çalışıyor" deme.
6. `CHANGELOG.md` (ne değişti), `README.md` (nasıl kullanılır), `CLAUDE.md` (yeni kural ya da tuzak).
7. Diff'te şifre ya da anahtar olmadığını kontrol et.
8. Commit, push ve PR yalnızca kullanıcı izin verdiyse; yoksa komutları ver.
