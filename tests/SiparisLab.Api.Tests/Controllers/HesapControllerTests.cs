using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SiparisLab.Api.Controllers;
using SiparisLab.Application.Interfaces;
using SiparisLab.Infrastructure.Kimlik;

namespace SiparisLab.Api.Tests.Controllers;

public class HesapControllerTests
{
    private readonly Mock<UserManager<Kullanici>> _kullanicilar;
    private readonly Mock<SignInManager<Kullanici>> _giris;
    private readonly Mock<IAktifKullanici> _aktif = new();
    private readonly Kullanici _ali = new() { Id = "k-1", Email = "ali@ornek.test", AdSoyad = "Ali Veli" };

    public HesapControllerTests()
    {
        // Identity sınıflarının yapıcıları çok parametre ister; testte kullanılmayanlar boş bırakılır.
        _kullanicilar = new Mock<UserManager<Kullanici>>(
            Mock.Of<IUserStore<Kullanici>>(), null!, null!, null!, null!, null!, null!, null!, null!);
        _giris = new Mock<SignInManager<Kullanici>>(
            _kullanicilar.Object, Mock.Of<IHttpContextAccessor>(), Mock.Of<IUserClaimsPrincipalFactory<Kullanici>>(),
            null!, null!, null!, null!);
        _kullanicilar.Setup(k => k.GetRolesAsync(_ali)).ReturnsAsync(["Musteri"]);
    }

    private HesapController Controller()
        => new(_kullanicilar.Object, _giris.Object,
            new TokenUretici(new JwtAyarlari { Anahtar = new string('x', 64) }), _aktif.Object);

    private void SifreSonucu(Microsoft.AspNetCore.Identity.SignInResult sonuc)
    {
        _kullanicilar.Setup(k => k.FindByEmailAsync(_ali.Email!)).ReturnsAsync(_ali);
        _giris.Setup(g => g.CheckPasswordSignInAsync(_ali, "sifre", true)).ReturnsAsync(sonuc);
    }

    private async Task<IActionResult> GirisAsync() => await Controller().Giris(new GirisIstegi(_ali.Email!, "sifre"));

    [Fact]
    public async Task Dogru_sifreyle_token_doner()
    {
        SifreSonucu(Microsoft.AspNetCore.Identity.SignInResult.Success);

        var sonuc = Assert.IsType<OkObjectResult>(await GirisAsync());

        Assert.NotEmpty(Assert.IsType<GirisYaniti>(sonuc.Value).Token);
    }

    [Theory]
    [InlineData(false, "Giriş başarısız")]
    [InlineData(true, "Hesap kilitli")]
    public async Task Yanlis_sifre_ya_da_kilitli_hesap_401_doner(bool kilitli, string baslik)
    {
        SifreSonucu(kilitli ? Microsoft.AspNetCore.Identity.SignInResult.LockedOut : Microsoft.AspNetCore.Identity.SignInResult.Failed);

        var sonuc = Assert.IsType<ObjectResult>(await GirisAsync());

        var sorun = Assert.IsType<ProblemDetails>(sonuc.Value);
        Assert.Equal(401, sorun.Status);
        Assert.Equal(baslik, sorun.Title);
    }

    [Fact]
    public async Task Olmayan_eposta_ayni_401_mesajini_doner()
    {
        var sonuc = Assert.IsType<ObjectResult>(await GirisAsync());

        Assert.Equal("Giriş başarısız", Assert.IsType<ProblemDetails>(sonuc.Value).Title);
        _giris.Verify(g => g.CheckPasswordSignInAsync(It.IsAny<Kullanici>(), It.IsAny<string>(), It.IsAny<bool>()), Times.Never);
    }

    [Fact]
    public async Task Ben_giris_yapanin_bilgisini_doner()
    {
        _aktif.Setup(a => a.Id).Returns(_ali.Id);
        _kullanicilar.Setup(k => k.FindByIdAsync(_ali.Id)).ReturnsAsync(_ali);

        var sonuc = Assert.IsType<OkObjectResult>(await Controller().Ben());

        Assert.Equal("Ali Veli", Assert.IsType<HesapYaniti>(sonuc.Value).AdSoyad);
    }

    [Fact]
    public async Task Ben_kullanici_silinmisse_401_doner()
    {
        _aktif.Setup(a => a.Id).Returns("yok");

        Assert.IsType<UnauthorizedResult>(await Controller().Ben());
    }
}
