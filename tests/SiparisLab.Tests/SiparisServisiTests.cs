using Moq;
using SiparisLab.Application;
using SiparisLab.Domain;

namespace SiparisLab.Tests
{
    public class SiparisServisiTests
    {
        private readonly Mock<ISiparisYazici> _yazici = new();
        private readonly Mock<ISiparisOlayYayinlayici> _yayinlayici = new();

        // Varsayılan: "Ali Veli" adlı müşteri giriş yapmış
        private SiparisServisi Servis(IAktifKullanici? kullanici = null)
            => new(_yazici.Object, _yayinlayici.Object, kullanici ?? SahteKullanici.Musteri());

        [Fact]
        public async Task Siparis_olusturulunca_kaydedilir_ve_olay_yayinlanir()
        {
            var siparis = await Servis().SiparisOlusturAsync(100m);
            _yazici.Verify(y => y.EkleAsync(siparis, It.IsAny<CancellationToken>()), Times.Once);
            _yayinlayici.Verify(y => y.YayinlaAsync(It.Is<SiparisOlusturuldu>(o => o.SiparisId == siparis.Id && o.Tutar == 100m), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Siparis_giris_yapan_musteri_adina_olusturulur()
        {
            var siparis = await Servis(SahteKullanici.Musteri("musteri-9", "Ayşe Kaya")).SiparisOlusturAsync(100m);

            Assert.Equal("musteri-9", siparis.MusteriId);
            Assert.Equal("Ayşe Kaya", siparis.MusteriAdi);   // ad formdan değil hesaptan gelir
        }

        [Fact]
        public async Task Giris_yapmamis_kullanici_siparis_olusturamaz()
        {
            await Assert.ThrowsAsync<YetkiHatasi>(() => Servis(SahteKullanici.GirisYapmamis()).SiparisOlusturAsync(100m));

            _yazici.VerifyNoOtherCalls();
            _yayinlayici.VerifyNoOtherCalls();
        }

        [Fact]
        public async Task Kayit_basarisizsa_olay_yayinlanmaz()
        {
            _yazici
                .Setup(y => y.EkleAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db yok"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => Servis().SiparisOlusturAsync(100m));

            _yayinlayici.Verify(
                y => y.YayinlaAsync(It.IsAny<SiparisOlusturuldu>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Gecersiz_tutarda_hic_bir_sey_cagrilmaz()
        {
            await Assert.ThrowsAsync<DomainHatasi>(() => Servis().SiparisOlusturAsync(-5m));

            _yazici.VerifyNoOtherCalls();
            _yayinlayici.VerifyNoOtherCalls();
        }
    }
}
