---
name: surum-cikar
description: Birleşmiş main'den yeni sürüm çıkarma adımları (CHANGELOG, SemVer, etiket). "Sürüm çıkar", "v0.5.0 yap", "etiket at" isteklerinde kullan.
---

# Sürüm çıkar

1. `git switch main && git pull`; `git status` temiz mi bak.
2. Sürüm numarasını seç (SemVer): yeni özellik -> MINOR, düzeltme -> PATCH, Api'yi bozan değişiklik -> 1.0 öncesinde MINOR.
3. `CHANGELOG.md`'de "Yayınlanmadı" başlığını `## [X.Y.Z] - YYYY-AA-GG` yap, üstüne boş bir "Yayınlanmadı" bırak. Bunu küçük bir PR ile main'e al (main'e doğrudan push yok).
4. Birleşince etiketi birleşmiş commit'e koy (komutları kullanıcıya ver, sen çalıştırma):
   `git tag vX.Y.Z` ve `git push origin vX.Y.Z`
5. `release.yml` GitHub sürüm sayfasını açar ve imajları `X.Y.Z` etiketiyle ghcr'a yollar. Actions sekmesinden yeşil olduğunu doğrula.
