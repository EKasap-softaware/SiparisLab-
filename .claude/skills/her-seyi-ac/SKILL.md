---
name: her-seyi-ac
description: SiparisLab'in tamamını (Docker servisleri, Ollama, Api, Web, Worker) başlatıp adresleri doğrular. "Her şeyi aç", "projeyi çalıştır" isteklerinde kullan.
---

# Her şeyi aç

1. Docker Desktop ve Ollama (`http://localhost:11434`) çalışıyor mu bak; kapalıysa başlat.
2. Proje kökünde `docker compose up -d`. `docker compose down -v` **asla** (veritabanı, sohbet geçmişi ve Langflow akışı silinir).
3. 5213 ve 5270 portları doluysa kullanıcı Visual Studio'dan çalıştırıyor olabilir: süreci kapatma, haber ver.
4. Arka planda:
   - `dotnet run --project src/SiparisLab.Api --launch-profile http`
   - `dotnet run --project src/SiparisLab.Web --launch-profile http`
   - `dotnet run --project src/SiparisLab.Worker`
5. Doğrula: `localhost:5213/health`, `localhost:5270/Hesap/Giris`, `localhost:7860/health`, `localhost:4000/health/liveliness`.
6. Açık uygulamalar DLL'leri kilitler: test ya da derleme öncesi durdurmak gerektiğini kullanıcıya söyle.
