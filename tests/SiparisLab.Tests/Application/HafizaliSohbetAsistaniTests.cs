using Moq;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Servisler;

namespace SiparisLab.Tests.Application;

public class HafizaliSohbetAsistaniTests
{
    private const string Kullanici = "musteri-1";

    private readonly Mock<ISohbetAsistani> _icAsistan = new();
    private readonly Mock<ISohbetHafizasi> _hafiza = new();
    private string? _bilgi;

    private HafizaliSohbetAsistani Asistan(params string[] notlar)
    {
        _hafiza
            .Setup(h => h.NotlariGetirAsync(Kullanici, It.IsAny<CancellationToken>()))
            .ReturnsAsync(notlar);
        _icAsistan
            .Setup(a => a.SorAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .Callback((string _, string _, string? bilgi, CancellationToken _) => _bilgi = bilgi)
            .ReturnsAsync("cevap");
        return new HafizaliSohbetAsistani(_icAsistan.Object, _hafiza.Object);
    }

    [Theory]
    [InlineData("hatırla: kapıya bırakılsın")]
    [InlineData("HATIRLA: kapıya bırakılsın")]
    [InlineData("hatirla: kapıya bırakılsın")]
    public async Task Hatirla_komutu_notu_kaydeder_ve_modele_gitmez(string mesaj)
    {
        await Asistan().SorAsync(mesaj, Kullanici);

        _hafiza.Verify(h => h.NotEkleAsync(Kullanici, "kapıya bırakılsın", It.IsAny<CancellationToken>()), Times.Once);
        _icAsistan.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Bos_not_kaydedilmez()
    {
        await Asistan().SorAsync("hatırla:   ", Kullanici);

        _hafiza.Verify(h => h.NotEkleAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Unut_komutu_hafizayi_siler()
    {
        await Asistan().SorAsync("unut", Kullanici);

        _hafiza.Verify(h => h.HepsiniSilAsync(Kullanici, It.IsAny<CancellationToken>()), Times.Once);
        _icAsistan.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Notlar_diger_bilgiyle_birlikte_modele_verilir()
    {
        var cevap = await Asistan("kapıya bırakılsın").SorAsync("merhaba", Kullanici, "siparis ozeti");

        Assert.Equal("cevap", cevap);
        Assert.Contains("siparis ozeti", _bilgi);
        Assert.Contains("- kapıya bırakılsın", _bilgi);
    }

    [Fact]
    public async Task Not_yoksa_bilgi_degismeden_gecer()
    {
        await Asistan().SorAsync("merhaba", Kullanici, "siparis ozeti");

        Assert.Equal("siparis ozeti", _bilgi);
    }
    [Fact]
    public async Task Buyuk_harfle_unut_da_hafizayi_siler()
    {
        // 1) Asistan() ile "UNUT" mesajını gönder
        await Asistan().SorAsync("UNUT", Kullanici);
        // 2) _hafiza.Verify ile HepsiniSilAsync'in bir kez çağrıldığını doğrula
        _hafiza.Verify(h => h.HepsiniSilAsync(Kullanici, It.IsAny<CancellationToken>()), Times.Once);
    }
}
