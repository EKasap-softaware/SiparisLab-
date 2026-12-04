using Microsoft.EntityFrameworkCore;
using SiparisLab.Application.Ortak;
using SiparisLab.Application.Siparisler.Sorgular.SiparisSayfasiGetir;
using SiparisLab.Domain.Siparisler;
using SiparisLab.Infrastructure;
using SiparisLab.Infrastructure.Veritabani.Repositories;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Api.IntegrationTests.Veritabani;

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
        {
            db.Siparisler.Add(siparis);
            await db.SaveChangesAsync();
        }

        await using var birinci = veritabani.Baglam();
        await using var ikinci = veritabani.Baglam();
        var a = await birinci.Siparisler.FirstOrDefaultAsync(s => s.Id == siparis.Id);
        var b = await ikinci.Siparisler.FirstOrDefaultAsync(s => s.Id == siparis.Id);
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
        for (var i = 1; i <= 3; i++)
        {
            db.Siparisler.Add(new Siparis(MusteriId, "Ali", i));
            await db.SaveChangesAsync();
            await Task.Delay(5);
        }

        // Yönetici olarak sorgulanır: bu boş test veritabanında yalnızca bu siparişler var.
        var handler = new SiparisSayfasiGetirHandler(new SiparisRepository(db), SahteKullanici.Admin());
        var sayfa = await handler.IsleAsync(new SiparisSayfasiGetirSorgusu(SiparisDurumu.Yeni, new SayfaIstegi(1, 2)));

        Assert.Equal(3, sayfa.ToplamKayit);
        Assert.Equal([3m, 2m], sayfa.Ogeler.Select(s => s.Tutar));
    }
}
