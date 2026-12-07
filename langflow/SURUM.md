# Langflow akış sürüm günlüğü

`siparis-asistani.json` değiştiğinde buraya bir satır ekle (tarih, ne değişti, neden). Yedeği yenilemeden önce
gizli alanların (OpenAI `api_key`, Mongo `sifre`) boş olduğunu doğrula.

| Tarih | Değişiklik | Neden |
|---|---|---|
| 2026-12 | OpenAI kutusu LiteLLM sanal anahtarını genel değişkenden (`LITELLM_VIRTUAL_KEY`) okur | Master key akışa girmesin |
| (önceki) | "Mongo Hafiza Oku"ya "Ek Bilgi" (`bilgi`) alanı | Sipariş özeti her soruyla akışa gitsin |
