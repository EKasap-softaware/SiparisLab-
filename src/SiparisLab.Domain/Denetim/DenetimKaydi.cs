namespace SiparisLab.Domain.Denetim;

// "Kim, ne zaman, neyi yaptı?" kaydı. Yalnızca eklenir, hiçbir yerde güncellenmez ya da silinmez.
// Yazan: SiparisDbContext (her kayıtta otomatik). Okuyan: yönetici.
public class DenetimKaydi
{
    public const int OzetEnFazla = 1000;

    private DenetimKaydi()
    {
    }

    public DenetimKaydi(string? kullaniciId, string kullaniciAdi, string islem, string varlik, Guid varlikId, string ozet)
    {
        Id = Guid.NewGuid();
        KullaniciId = kullaniciId;
        KullaniciAdi = kullaniciAdi;
        Islem = islem;
        Varlik = varlik;
        VarlikId = varlikId;
        Ozet = ozet.Length > OzetEnFazla ? ozet[..OzetEnFazla] : ozet;
        Tarih = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public string? KullaniciId { get; private set; }   // null: kullanıcı yok (sistem işi)
    public string KullaniciAdi { get; private set; } = "";
    public string Islem { get; private set; } = "";     // Oluşturuldu / Değişti / Silindi
    public string Varlik { get; private set; } = "";    // Siparis, Personel...
    public Guid VarlikId { get; private set; }
    public string Ozet { get; private set; } = "";      // "Durum: Yeni → Odendi"
    public DateTime Tarih { get; private set; }
}
