using System.Text.Json;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Infrastructure.Mesajlasma;

// Aynı istek içinde repository ile aynı DbContext'i kullanır (scoped); SaveChanges ikisini birlikte yazar.
public class EfOlayKutusu : IOlayKutusu
{
    private readonly SiparisDbContext _db;

    public EfOlayKutusu(SiparisDbContext db) => _db = db;

    public void Ekle(SiparisOlusturuldu olay)
        => _db.OutboxMesajlari.Add(new OutboxMesaji
        {
            Id = Guid.NewGuid(),
            Icerik = JsonSerializer.Serialize(olay),
            OlusturmaTarihi = DateTime.UtcNow
        });
}
