using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Izinler;
using SiparisLab.Application.Ozet;
using SiparisLab.Application.Siparisler;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Departmanlar;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Personeller;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Tests.Ozet;

public class OzetServiceTests
{
    private readonly Mock<ISiparisRepository> _siparisDepo = new();
    private readonly Mock<IIzinRepository> _izinDepo = new();
    private readonly Mock<IPersonelRepository> _personelDepo = new();
    private readonly Mock<IDepartmanRepository> _departmanDepo = new();
    private readonly List<Siparis> _siparisler = [];

    public OzetServiceTests()
    {
        _siparisDepo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), It.IsAny<SiparisDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_siparisler);
        _izinDepo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), It.IsAny<IzinDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _personelDepo.Setup(d => d.ListeleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Personel("u1", "Ayşe", Guid.NewGuid(), "Uzman", new DateOnly(2025, 1, 1))]);
        _departmanDepo.Setup(d => d.ListeleAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Departman("Satış"), new Departman("Muhasebe")]);
    }

    private OzetService Servis(Mock<IAktifKullanici>? kullanici = null)
    {
        var aktif = (kullanici ?? Sahte.Musteri()).Object;
        return new OzetService(
            new SiparisService(_siparisDepo.Object, Mock.Of<IUnitOfWork>(), aktif),
            new IzinService(_izinDepo.Object, _personelDepo.Object, Mock.Of<IUnitOfWork>(), aktif),
            _personelDepo.Object, _departmanDepo.Object, aktif);
    }

    [Fact]
    public async Task Sayilar_ve_ciro_yalnizca_odenmis_siparisleri_sayar()
    {
        _siparisler.Add(Sahte.Siparis(10m));
        var odendi = Sahte.Siparis(40m);
        odendi.Ode();
        _siparisler.Add(odendi);
        var iptal = Sahte.Siparis(99m);
        iptal.IptalEt();
        _siparisler.Add(iptal);

        var ozet = await Servis().GetirAsync();

        Assert.Equal(3, ozet.ToplamSiparis);
        Assert.Equal(1, ozet.YeniSiparis);
        Assert.Equal(1, ozet.OdenenSiparis);
        Assert.Equal(1, ozet.IptalSiparis);
        Assert.Equal(40m, ozet.Ciro);
    }

    [Fact]
    public async Task Grafik_alti_ay_gosterir_ve_bu_ayin_cirosu_sondadir()
    {
        var odendi = Sahte.Siparis(40m);
        odendi.Ode();
        _siparisler.Add(odendi);

        var ozet = await Servis().GetirAsync(DateTime.UtcNow);

        Assert.Equal(6, ozet.SonAylar.Count);
        Assert.Equal(40m, ozet.SonAylar[^1].Tutar);
        Assert.All(ozet.SonAylar.Take(5), a => Assert.Equal(0m, a.Tutar));
    }

    [Fact]
    public async Task Son_siparisler_en_fazla_bes_tanedir()
    {
        for (var i = 0; i < 8; i++)
            _siparisler.Add(Sahte.Siparis());

        var ozet = await Servis().GetirAsync();

        Assert.Equal(5, ozet.SonSiparisler.Count);
    }

    [Fact]
    public async Task Personel_ve_departman_sayisi_yalnizca_yoneticiye_verilir()
    {
        var musteri = await Servis().GetirAsync();
        Assert.Null(musteri.PersonelSayisi);
        Assert.Null(musteri.DepartmanSayisi);

        var admin = await Servis(Sahte.Admin()).GetirAsync();
        Assert.Equal(1, admin.PersonelSayisi);
        Assert.Equal(2, admin.DepartmanSayisi);
    }

    [Fact]
    public async Task Bekleyen_izin_sayisi_izin_servisinden_gelir()
    {
        var ayse = new Personel("u1", "Ayşe", Guid.NewGuid(), "Uzman", new DateOnly(2025, 1, 1));
        _izinDepo.Setup(d => d.ListeleAsync(It.IsAny<string?>(), IzinDurumu.Bekliyor, It.IsAny<CancellationToken>()))
            .ReturnsAsync([new IzinTalebi(ayse, new DateOnly(2026, 7, 1), new DateOnly(2026, 7, 2), null)]);

        var ozet = await Servis(Sahte.Admin()).GetirAsync();

        Assert.Equal(1, ozet.BekleyenIzin);
    }

    [Fact]
    public async Task Giris_yapmamis_kullanici_ozet_goremez()
    {
        await Assert.ThrowsAsync<SiparisLab.Domain.Ortak.YetkiHatasi>(() => Servis(Sahte.GirisYapmamis()).GetirAsync());
    }
}
