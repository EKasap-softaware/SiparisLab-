using SiparisLab.Application.Interfaces;
using SiparisLab.Application.Izinler;
using SiparisLab.Application.Tests.Ortak;
using SiparisLab.Domain.Izinler;
using SiparisLab.Domain.Ortak;
using SiparisLab.Domain.Personeller;

namespace SiparisLab.Application.Tests.Izinler;

public class IzinServiceTests
{
    private static readonly DateOnly Bir = new(2026, 7, 1);
    private static readonly Personel Ayse = new(Sahte.MusteriId, "Ayşe", Guid.NewGuid(), "Uzman", new DateOnly(2025, 1, 1));

    private readonly Mock<IIzinRepository> _izinler = new();
    private readonly Mock<IPersonelRepository> _personeller = new();
    private readonly Mock<IUnitOfWork> _kayit = new();

    private void PersonelKaydiVar()
        => _personeller.Setup(p => p.KullaniciyaGoreBulAsync(Sahte.MusteriId, It.IsAny<CancellationToken>())).ReturnsAsync(Ayse);

    private IzinService Servis(Mock<IAktifKullanici>? kullanici = null)
        => new(_izinler.Object, _personeller.Object, _kayit.Object, (kullanici ?? Sahte.Musteri()).Object);

    private Task Iste() => Servis().TalepOlusturAsync(new IzinTalebiIstegi(Bir, Bir.AddDays(2), null));

    private void KayitSayisi(Times kac) => _kayit.Verify(k => k.SaveChangesAsync(It.IsAny<CancellationToken>()), kac);

    private IzinTalebi BekleyenIzin()
    {
        var izin = new IzinTalebi(Ayse, Bir, Bir, null);
        _izinler.Setup(i => i.BulAsync(izin.Id, It.IsAny<CancellationToken>())).ReturnsAsync(izin);
        return izin;
    }

    [Fact]
    public async Task Personel_kendi_adina_izin_ister()
    {
        PersonelKaydiVar();

        await Iste();

        _izinler.Verify(i => i.Ekle(It.Is<IzinTalebi>(x => x.PersonelId == Ayse.Id)), Times.Once);
        KayitSayisi(Times.Once());
    }

    [Fact]
    public async Task Personel_kaydi_olmayan_izin_isteyemez()
    {
        await Assert.ThrowsAsync<YetkiHatasi>(() => Iste());

        KayitSayisi(Times.Never());
    }

    [Fact]
    public async Task Cakisan_izin_acilmaz()
    {
        PersonelKaydiVar();
        _izinler.Setup(i => i.CakisanVarMiAsync(Ayse.Id, Bir, Bir.AddDays(2), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DomainHatasi>(() => Iste());

        KayitSayisi(Times.Never());
    }

    [Fact]
    public async Task Yonetici_onaylar_ve_reddeder()
    {
        var onaylanacak = BekleyenIzin();
        var reddedilecek = BekleyenIzin();
        var admin = Sahte.Admin();

        Assert.True(await Servis(admin).OnaylaAsync(onaylanacak.Id));
        Assert.True(await Servis(admin).ReddetAsync(reddedilecek.Id));

        Assert.Equal(IzinDurumu.Onaylandi, onaylanacak.Durum);
        Assert.Equal(IzinDurumu.Reddedildi, reddedilecek.Durum);
        KayitSayisi(Times.Exactly(2));
    }

    [Fact]
    public async Task Personel_kendi_iznini_onaylayamaz()
    {
        var izin = BekleyenIzin();
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis().OnaylaAsync(izin.Id));
        await Assert.ThrowsAsync<YetkiHatasi>(() => Servis().ReddetAsync(izin.Id));

        Assert.Equal(IzinDurumu.Bekliyor, izin.Durum);
    }

    [Fact]
    public async Task Olmayan_talep_false_doner()
        => Assert.False(await Servis(Sahte.Admin()).OnaylaAsync(Guid.NewGuid()));

    [Theory]
    [InlineData(true, null)]
    [InlineData(false, Sahte.MusteriId)]
    public async Task Yonetici_herkesi_digerleri_kendini_listeler(bool yonetici, string? beklenenFiltre)
    {
        _izinler.Setup(i => i.ListeleAsync(It.IsAny<string?>(), It.IsAny<IzinDurumu?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        var kullanici = yonetici ? Sahte.Admin() : Sahte.Musteri();

        await Servis(kullanici).ListeleAsync();

        _izinler.Verify(i => i.ListeleAsync(beklenenFiltre, null, It.IsAny<CancellationToken>()), Times.Once);
    }
}
