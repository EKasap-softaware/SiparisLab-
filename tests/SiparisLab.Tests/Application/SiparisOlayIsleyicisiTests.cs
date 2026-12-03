using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Olaylar;
using SiparisLab.Application.Servisler;

namespace SiparisLab.Tests.Application;

public class SiparisOlayIsleyicisiTests
{
    private static readonly SiparisOlusturuldu Olay = new(Guid.NewGuid(), "Ali Veli", 10m, DateTime.UtcNow);

    private readonly BellekKaydi _kayit = new();

    private SiparisOlayIsleyicisi Isleyici(params ISiparisOlusturulduIsleyici[] isleyiciler)
        => new(isleyiciler, _kayit, new YenidenDenemeAyarlari { DenemeSayisi = 3, Bekleme = TimeSpan.Zero });

    [Fact]
    public async Task Tum_isleyiciler_calisir()
    {
        var log = new LogSahtesi();
        var eposta = new EpostaSahtesi();

        await Isleyici(log, eposta).IsleAsync("m1", Olay);

        Assert.Equal(1, log.Cagri);
        Assert.Equal(1, eposta.Cagri);
    }

    [Fact]
    public async Task Ayni_mesaj_ikinci_kez_gelirse_isleyici_tekrar_calismaz()
    {
        var eposta = new EpostaSahtesi();

        await Isleyici(eposta).IsleAsync("m1", Olay);
        await Isleyici(eposta).IsleAsync("m1", Olay);

        Assert.Equal(1, eposta.Cagri);
    }

    [Fact]
    public async Task Gecici_hata_tekrar_denenir()
    {
        var eposta = new EpostaSahtesi { KacKezPatlasin = 2 };

        await Isleyici(eposta).IsleAsync("m1", Olay);

        Assert.Equal(3, eposta.Cagri);
    }

    [Fact]
    public async Task Surekli_hata_ucuncu_denemeden_sonra_disari_firlatilir()
    {
        var eposta = new EpostaSahtesi { KacKezPatlasin = 99 };

        await Assert.ThrowsAsync<InvalidOperationException>(() => Isleyici(eposta).IsleAsync("m1", Olay));

        Assert.Equal(3, eposta.Cagri);
        Assert.Empty(_kayit.Anahtarlar);
    }

    [Fact]
    public async Task Mesaj_yeniden_gelince_basarili_isleyici_atlanir_basarisiz_olan_calisir()
    {
        var log = new LogSahtesi();
        var eposta = new EpostaSahtesi { KacKezPatlasin = 3 };

        await Assert.ThrowsAsync<InvalidOperationException>(() => Isleyici(log, eposta).IsleAsync("m1", Olay));
        await Isleyici(log, eposta).IsleAsync("m1", Olay);

        Assert.Equal(1, log.Cagri);
        Assert.Equal(4, eposta.Cagri);
    }

    private class BellekKaydi : IIslenenMesajKaydi
    {
        public HashSet<string> Anahtarlar { get; } = [];

        public Task<bool> IslendiMiAsync(string anahtar, CancellationToken ct = default)
            => Task.FromResult(Anahtarlar.Contains(anahtar));

        public Task IsaretleAsync(string anahtar, CancellationToken ct = default)
        {
            Anahtarlar.Add(anahtar);
            return Task.CompletedTask;
        }
    }

    private abstract class SayanIsleyici : ISiparisOlusturulduIsleyici
    {
        public int Cagri { get; private set; }
        public int KacKezPatlasin { get; set; }

        public Task IsleAsync(SiparisOlusturuldu olay, CancellationToken ct = default)
        {
            Cagri++;
            return Cagri <= KacKezPatlasin
                ? throw new InvalidOperationException("sunucuya ulaşılamadı")
                : Task.CompletedTask;
        }
    }

    private class LogSahtesi : SayanIsleyici;

    private class EpostaSahtesi : SayanIsleyici;
}
