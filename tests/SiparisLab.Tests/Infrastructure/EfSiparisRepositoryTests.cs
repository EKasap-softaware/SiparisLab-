using Microsoft.EntityFrameworkCore;
using SiparisLab.Domain;
using SiparisLab.Infrastructure.Veritabani;
using SiparisLab.Tests.Ortak;

namespace SiparisLab.Tests.Infrastructure;

public class EfSiparisRepositoryTests
{
    // Her test kendi bellek içi veritabanını kullanır (ad benzersiz), testler birbirini etkilemez.
    private static SiparisDbContext YeniBaglam(string veritabani)
    {
        var secenekler = new DbContextOptionsBuilder<SiparisDbContext>()
            .UseInMemoryDatabase(veritabani)
            .Options;
        return new SiparisDbContext(secenekler);
    }

    [Fact]
    public async Task EkleAsync_siparisi_veritabanina_yazar()
    {
        var ad = Guid.NewGuid().ToString();
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 150m);

        await using (var yazmaBaglam = YeniBaglam(ad))
            await new EfSiparisRepository(yazmaBaglam).EkleAsync(siparis);

        await using var okumaBaglam = YeniBaglam(ad);
        var okunan = await new EfSiparisRepository(okumaBaglam).IdIleGetirAsync(siparis.Id);

        Assert.NotNull(okunan);
        Assert.Equal("Ali", okunan!.MusteriAdi);
        Assert.Equal(150m, okunan.Tutar);
    }

    [Fact]
    public async Task IdIleGetirAsync_olmayan_id_icin_null_doner()
    {
        await using var baglam = YeniBaglam(Guid.NewGuid().ToString());

        var sonuc = await new EfSiparisRepository(baglam).IdIleGetirAsync(Guid.NewGuid());

        Assert.Null(sonuc);
    }

    [Fact]
    public async Task KaydetAsync_okunup_degistirilen_siparisi_yazar()
    {
        var ad = Guid.NewGuid().ToString();
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 150m);
        await using (var b1 = YeniBaglam(ad))
            await new EfSiparisRepository(b1).EkleAsync(siparis);

        await using (var b2 = YeniBaglam(ad))
        {
            var repo = new EfSiparisRepository(b2);
            var okunan = await repo.IdIleGetirAsync(siparis.Id);   // izlenen nesne
            okunan!.Ode();
            await repo.KaydetAsync();                              // UPDATE
        }

        await using var b3 = YeniBaglam(ad);
        var son = await new EfSiparisRepository(b3).IdIleGetirAsync(siparis.Id);
        Assert.Equal(SiparisDurumu.Odendi, son!.Durum);
    }

    [Fact]
    public async Task SilAsync_siparisi_veritabanindan_siler()
    {
        var ad = Guid.NewGuid().ToString();
        var siparis = new Siparis(SahteKullanici.MusteriId, "Ali", 150m);
        siparis.IptalEt();
        await using (var b1 = YeniBaglam(ad))
            await new EfSiparisRepository(b1).EkleAsync(siparis);

        await using (var b2 = YeniBaglam(ad))
        {
            var repo = new EfSiparisRepository(b2);
            var okunan = await repo.IdIleGetirAsync(siparis.Id);   // izlenen nesne
            await repo.SilAsync(okunan!);                          // DELETE
        }

        await using var b3 = YeniBaglam(ad);
        var son = await new EfSiparisRepository(b3).IdIleGetirAsync(siparis.Id);
        Assert.Null(son);
    }

    [Fact]
    public async Task ListeleAsync_duruma_gore_filtreler()
    {
        var ad = Guid.NewGuid().ToString();
        var yeni = new Siparis(SahteKullanici.MusteriId, "Ali", 10m);
        var odenen = new Siparis(SahteKullanici.MusteriId, "Veli", 20m);
        odenen.Ode();

        await using (var yazma = YeniBaglam(ad))
        {
            var repo = new EfSiparisRepository(yazma);
            await repo.EkleAsync(yeni);
            await repo.EkleAsync(odenen);
        }

        await using var okuma = YeniBaglam(ad);
        var okuyucu = new EfSiparisRepository(okuma);

        var hepsi = await okuyucu.ListeleAsync();
        var sadeceOdenen = await okuyucu.ListeleAsync(SiparisDurumu.Odendi);

        Assert.Equal(2, hepsi.Count);
        Assert.Single(sadeceOdenen);
        Assert.Equal("Veli", sadeceOdenen[0].MusteriAdi);
    }

    [Fact]
    public async Task ListeleAsync_musteriye_gore_filtreler()
    {
        var ad = Guid.NewGuid().ToString();
        await using (var yazma = YeniBaglam(ad))
        {
            var repo = new EfSiparisRepository(yazma);
            await repo.EkleAsync(new Siparis(SahteKullanici.MusteriId, "Ali", 10m));
            await repo.EkleAsync(new Siparis(SahteKullanici.BaskaMusteriId, "Veli", 20m));
        }

        await using var okuma = YeniBaglam(ad);
        var okuyucu = new EfSiparisRepository(okuma);

        var alininkiler = await okuyucu.ListeleAsync(musteriId: SahteKullanici.MusteriId);
        var hepsi = await okuyucu.ListeleAsync();

        Assert.Single(alininkiler);
        Assert.Equal("Ali", alininkiler[0].MusteriAdi);
        Assert.Equal(2, hepsi.Count);
    }

    [Fact]
    public async Task ListeleAsync_en_yeni_siparisi_basa_koyar()
    {
        var ad = Guid.NewGuid().ToString();
        var eski = new Siparis(SahteKullanici.MusteriId, "Eski", 10m);
        await using (var yazma = YeniBaglam(ad))
            await new EfSiparisRepository(yazma).EkleAsync(eski);

        await Task.Delay(20);
        var yeni = new Siparis(SahteKullanici.MusteriId, "Yeni", 10m);
        await using (var yazma = YeniBaglam(ad))
            await new EfSiparisRepository(yazma).EkleAsync(yeni);

        await using var okuma = YeniBaglam(ad);
        var liste = await new EfSiparisRepository(okuma).ListeleAsync();

        Assert.Equal("Yeni", liste[0].MusteriAdi);
        Assert.Equal("Eski", liste[1].MusteriAdi);
    }
}
