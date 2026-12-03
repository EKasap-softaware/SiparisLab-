using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Sayfalama;
using SiparisLab.Domain;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Veritabani;

namespace SiparisLab.Tests.Entegrasyon;

public class PostgresTests
{
    // Siparişin sahibi gerçekten var olmalı (yabancı anahtar): migration'ların tohumladığı admin kullanılır.
    private const string MusteriId = KimlikTohumlari.AdminId;

    [PostgresGerektirir]
    public async Task Ayni_siparisi_iki_islem_degistirirse_ikincisi_reddedilir()
    {
        await using var veritabani = await PostgresVeritabani.KurAsync();
        var siparis = new Siparis(MusteriId, "Ali", 10m);
        await using (var db = veritabani.Baglam())
            await new EfSiparisRepository(db).EkleAsync(siparis);

        await using var birinci = veritabani.Baglam();
        await using var ikinci = veritabani.Baglam();
        var a = await new EfSiparisRepository(birinci).IdIleGetirAsync(siparis.Id);
        var b = await new EfSiparisRepository(ikinci).IdIleGetirAsync(siparis.Id);
        a!.Ode();
        b!.IptalEt();
        await birinci.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => ikinci.SaveChangesAsync());
    }

    [PostgresGerektirir]
    public async Task Sayfalama_gercek_veritabaninda_yeniden_eskiye_siralar()
    {
        await using var veritabani = await PostgresVeritabani.KurAsync();
        await using var db = veritabani.Baglam();
        var depo = new EfSiparisRepository(db);
        for (var i = 1; i <= 3; i++)
        {
            await depo.EkleAsync(new Siparis(MusteriId, "Ali", i));
            await Task.Delay(5);
        }

        var sayfa = await depo.SayfaGetirAsync(SiparisDurumu.Yeni, MusteriId, new SayfaIstegi(1, 2));

        Assert.Equal(3, sayfa.ToplamKayit);
        Assert.Equal([3m, 2m], sayfa.Ogeler.Select(s => s.Tutar));
    }
}
