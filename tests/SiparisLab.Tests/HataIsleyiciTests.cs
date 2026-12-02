// tests/SiparisLab.Tests/HataIsleyiciTests.cs
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SiparisLab.Api;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests;

public class HataIsleyiciTests
{
    private static DefaultHttpContext YeniBaglam()
    {
        var baglam = new DefaultHttpContext();
        baglam.Response.Body = new MemoryStream();
        return baglam;
    }

    // Program.cs'teki AddProblemDetails() ile aynı gerçek servis: işleyiciler gövdeyi bununla yazar.
    // AddOptions: gerçek uygulamada host ekler; boş ServiceCollection'da elle eklemek gerekir.
    private static IProblemDetailsService ProblemDetails()
        => new ServiceCollection().AddOptions().AddProblemDetails().BuildServiceProvider()
            .GetRequiredService<IProblemDetailsService>();

    private static string GovdeOku(DefaultHttpContext baglam)
    {
        baglam.Response.Body.Position = 0;
        return new StreamReader(baglam.Response.Body).ReadToEnd();
    }

    [Fact]
    public async Task DomainHatasi_400_ve_mesaji_dondurur()
    {
        var baglam = YeniBaglam();

        var islendi = await new DomainHatasiIsleyici(ProblemDetails())
            .TryHandleAsync(baglam, new DomainHatasi("Tutar sıfırdan büyük olmalı."), CancellationToken.None);

        Assert.True(islendi);
        Assert.Equal(StatusCodes.Status400BadRequest, baglam.Response.StatusCode);
        Assert.Contains("Tutar sıfırdan büyük olmalı.", GovdeOku(baglam));
        Assert.Equal("application/problem+json", baglam.Response.ContentType);
    }

    [Fact]
    public async Task DomainHatasi_olmayan_hatayi_islemez()
    {
        var baglam = YeniBaglam();

        var islendi = await new DomainHatasiIsleyici(ProblemDetails())
            .TryHandleAsync(baglam, new InvalidOperationException("başka hata"), CancellationToken.None);

        Assert.False(islendi);
    }

    [Fact]
    public async Task Eszamanlilik_hatasi_409_dondurur()
    {
        var baglam = YeniBaglam();

        var islendi = await new EszamanlilikHatasiIsleyici(ProblemDetails())
            .TryHandleAsync(baglam, new DbUpdateConcurrencyException("çakışma"), CancellationToken.None);

        Assert.True(islendi);
        Assert.Equal(StatusCodes.Status409Conflict, baglam.Response.StatusCode);
    }

    [Fact]
    public async Task Eszamanlilik_isleyici_baska_hatayi_islemez()
    {
        var baglam = YeniBaglam();

        var islendi = await new EszamanlilikHatasiIsleyici(ProblemDetails())
            .TryHandleAsync(baglam, new DomainHatasi("x"), CancellationToken.None);

        Assert.False(islendi);
    }

    [Fact]
    public async Task Yetki_hatasi_403_ve_mesaji_dondurur()
    {
        var baglam = YeniBaglam();

        var islendi = await new YetkiHatasiIsleyici(ProblemDetails())
            .TryHandleAsync(baglam, new YetkiHatasi("Sipariş silme yetkisi yalnızca yöneticidedir."), CancellationToken.None);

        Assert.True(islendi);
        Assert.Equal(StatusCodes.Status403Forbidden, baglam.Response.StatusCode);
        Assert.Contains("yalnızca yöneticidedir", GovdeOku(baglam));
    }
}
