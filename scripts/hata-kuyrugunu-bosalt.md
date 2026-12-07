# Hata kuyruğu (dead-letter) nasıl okunur ve yeniden oynatılır

Bir mesaj işlenemezse `BildirimWorker` onu `BasicNack(requeue: false)` ile reddeder; RabbitMQ kuyruğun
`x-dead-letter-routing-key` ayarına göre mesajı **hata kuyruğuna** taşır (adı appsettings `RabbitMq:HataKuyrugu`).

1. Paneli aç: http://localhost:15672 (kullanıcı `guest`, şifre `.env`'deki RABBITMQ_PASSWORD) -> Queues -> hata kuyruğu.
2. **Get messages** ile mesajı oku: gövde (JSON), `type` ve `message_id` özelliklerine bak. `x-death` başlığı neden/ne zaman reddedildiğini söyler.
3. Nedeni düzelt (ör. `BildirimWorker` `switch`'ine eksik olay türünü ekle, ya da hatalı JSON'u temizle).
4. Yeniden oynat: **Move messages** bölümü `shovel` eklentisiyle gelir; bir kez aç ve paneli yenile:
   `docker exec siparislab-rabbitmq rabbitmq-plugins enable rabbitmq_shovel rabbitmq_shovel_management`
   Sonra Queues -> hata kuyruğu -> **Move messages** ile ana kuyruğa (`siparis-olaylari`) taşı. Tüketici tekrar işler;
   `islenen_mesajlar` anahtarı sayesinde daha önce işlenmiş olsa bile çift bildirim oluşmaz.
5. Mesaj gerçekten çöpse **Purge** ile kuyruğu boşalt.
