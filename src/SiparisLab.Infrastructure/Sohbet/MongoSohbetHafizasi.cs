using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Driver;
using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Ortak;

namespace SiparisLab.Infrastructure.Sohbet;

public class MongoSohbetHafizasi : ISohbetHafizasi
{
    // Hem saklanan hem modele giden en fazla not sayısı (en yeniler kalır).
    private const int NotSiniri = 20;
    // Bu süreden eski notları MongoDB kendisi siler (TTL index).
    private static readonly TimeSpan NotOmru = TimeSpan.FromDays(365);

    private bool _indekslerKuruldu;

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

    public Task<IReadOnlyList<HafizaNotu>> NotlariGetirAsync(string kullaniciId, CancellationToken ct = default)
        => CalistirAsync<IReadOnlyList<HafizaNotu>>(async () =>
        {
            var belgeler = await _notlar.Find(n => n.KullaniciId == kullaniciId)
                .SortByDescending(n => n.Id)
                .Limit(NotSiniri)
                .ToListAsync(ct);
            belgeler.Reverse(); // modele eskiden yeniye
            return belgeler.Select(n => new HafizaNotu(n.Id.ToString(), n.Metin)).ToList();
        });

    public Task<NotEklemeSonucu> NotEkleAsync(string kullaniciId, string not, CancellationToken ct = default)
        => CalistirAsync(async () =>
        {
            await IndeksleriKurAsync(ct);

            // Aynı not iki kez saklanmaz: hafıza şişmesin, model aynı şeyi tekrar okumasın.
            if (await _notlar.Find(n => n.KullaniciId == kullaniciId && n.Metin == not).AnyAsync(ct))
                return NotEklemeSonucu.ZatenVar;

            await _notlar.InsertOneAsync(
                new NotBelgesi { KullaniciId = kullaniciId, Metin = not, Tarih = DateTime.UtcNow },
                cancellationToken: ct);

            // Hafıza sınırsız büyümez: sınırı aşan en eski notlar silinir.
            var eskiler = await _notlar.Find(n => n.KullaniciId == kullaniciId)
                .SortByDescending(n => n.Id)
                .Skip(NotSiniri)
                .Project(n => n.Id)
                .ToListAsync(ct);
            if (eskiler.Count == 0)
                return NotEklemeSonucu.Eklendi;

            await _notlar.DeleteManyAsync(n => eskiler.Contains(n.Id), ct);
            return NotEklemeSonucu.EklendiEskiSilindi;
        });

    // Filtrede KullaniciId de var: kullanıcı başkasının notunu kimliğini bilse de silemez.
    public Task<bool> NotSilAsync(string kullaniciId, string notId, CancellationToken ct = default)
        => CalistirAsync(async () =>
        {
            if (!ObjectId.TryParse(notId, out var id))
                return false;
            var sonuc = await _notlar.DeleteOneAsync(n => n.Id == id && n.KullaniciId == kullaniciId, ct);
            return sonuc.DeletedCount > 0;
        });

    // Kullanıcının hem notlarını hem sohbet geçmişini siler.
    public Task HepsiniSilAsync(string kullaniciId, CancellationToken ct = default)
        => CalistirAsync(async () =>
        {
            await _notlar.DeleteManyAsync(n => n.KullaniciId == kullaniciId, ct);
            await _mesajlar.DeleteManyAsync(Builders<BsonDocument>.Filter.Eq("session_id", kullaniciId), ct);
            return true;
        });

    // Uygulama çalıştığı sürece bir kez, ilk yazmada kurulur (açılışta Mongo kapalı olsa da uygulama açılır).
    // Kurulum başarısız olursa bayrak false kalır ve sonraki yazmada tekrar denenir.
    private async Task IndeksleriKurAsync(CancellationToken ct)
    {
        if (_indekslerKuruldu)
            return;

        var anahtar = Builders<NotBelgesi>.IndexKeys;
        await _notlar.Indexes.CreateManyAsync(
            [
                // Sorgular hep kullanıcıya göre.
                new CreateIndexModel<NotBelgesi>(anahtar.Ascending(n => n.KullaniciId)),
                // TTL: "tarih" alanı NotOmru'ndan eskiyse belge silinir.
                new CreateIndexModel<NotBelgesi>(anahtar.Ascending(n => n.Tarih),
                    new CreateIndexOptions { ExpireAfter = NotOmru })
            ],
            ct);
        _indekslerKuruldu = true;
    }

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
