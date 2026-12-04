using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Ortak;

namespace SiparisLab.Infrastructure.Sohbet;

public class MongoSohbetHafizasi : ISohbetHafizasi
{
    // Modele her soruda gittiği için sınırlı: en yeni 20 not.
    private const int NotSiniri = 20;

    private readonly IMongoCollection<NotBelgesi> _notlar;
    private readonly IMongoCollection<BsonDocument> _mesajlar;

    // MongoClient bağlantı havuzunu kendisi yönetir; uygulama boyunca tek örnek kullanılır (singleton).
    public MongoSohbetHafizasi(MongoAyarlari ayarlar)
    {
        var secenekler = new MongoClientSettings
        {
            Server = new MongoServerAddress(ayarlar.Host, ayarlar.Port),
            // Varsayılan 30 saniye: Mongo kapalıysa kullanıcı o kadar beklemesin.
            ServerSelectionTimeout = TimeSpan.FromSeconds(5)
        };
        if (!string.IsNullOrEmpty(ayarlar.Sifre))
            secenekler.Credential = MongoCredential.CreateCredential("admin", ayarlar.KullaniciAdi, ayarlar.Sifre);

        var veritabani = new MongoClient(secenekler).GetDatabase(ayarlar.Veritabani);
        _notlar = veritabani.GetCollection<NotBelgesi>("notlar");
        _mesajlar = veritabani.GetCollection<BsonDocument>("mesajlar"); // Langflow yazar
    }

    public Task<IReadOnlyList<string>> NotlariGetirAsync(string kullaniciId, CancellationToken ct = default)
        => CalistirAsync<IReadOnlyList<string>>(async () =>
        {
            var belgeler = await _notlar.Find(n => n.KullaniciId == kullaniciId)
                .SortByDescending(n => n.Id)
                .Limit(NotSiniri)
                .ToListAsync(ct);
            belgeler.Reverse(); // modele eskiden yeniye
            return belgeler.Select(n => n.Metin).ToList();
        });

    public Task NotEkleAsync(string kullaniciId, string not, CancellationToken ct = default)
        => CalistirAsync(async () =>
        {
            // Index: sorgular hep kullanıcıya göre. Zaten varsa Mongo bir şey yapmaz.
            await _notlar.Indexes.CreateOneAsync(
                new CreateIndexModel<NotBelgesi>(Builders<NotBelgesi>.IndexKeys.Ascending(n => n.KullaniciId)),
                cancellationToken: ct);
            await _notlar.InsertOneAsync(
                new NotBelgesi { KullaniciId = kullaniciId, Metin = not, Tarih = DateTime.UtcNow },
                cancellationToken: ct);
            return true;
        });

    // Kullanıcının hem notlarını hem sohbet geçmişini siler.
    public Task HepsiniSilAsync(string kullaniciId, CancellationToken ct = default)
        => CalistirAsync(async () =>
        {
            await _notlar.DeleteManyAsync(n => n.KullaniciId == kullaniciId, ct);
            await _mesajlar.DeleteManyAsync(Builders<BsonDocument>.Filter.Eq("session_id", kullaniciId), ct);
            return true;
        });

    private static async Task<T> CalistirAsync<T>(Func<Task<T>> is_)
    {
        try
        {
            return await is_();
        }
        catch (Exception ex) when (ex is MongoException or TimeoutException)
        {
            throw new HafizaErisimHatasi(ex);
        }
    }

    private class NotBelgesi
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("kullanici_id")]
        public string KullaniciId { get; set; } = "";

        [BsonElement("metin")]
        public string Metin { get; set; } = "";

        [BsonElement("tarih")]
        public DateTime Tarih { get; set; }
    }
}
