using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SiparisLab.Application;
using SiparisLab.Domain;


namespace SiparisLab.Tests
{
    public class SiparisServisiTests
    {
        private readonly Mock<ISiparisYazici> _yazici = new();
        private readonly Mock<ISiparisOlayYayinlayici>_yayinlayici=new();
        private readonly SiparisServisi _servis;
        public SiparisServisiTests()
        {
            _servis=new SiparisServisi(_yazici.Object, _yayinlayici.Object);
        }
        [Fact]
        public async Task Siparis_olusturulunca_kaydedilir_ve_olay_yayinlanir()
        {
            var siparis = await _servis.SiparisOlusturAsync("Ali", 100m);
            _yazici.Verify(y=>y.EkleAsync(siparis,It.IsAny<CancellationToken>())
            ,Times.Once);
            _yayinlayici.Verify(Y=>Y.YayinlaAsync(It.Is<SiparisOlusturuldu>(o=> o.SiparisId==siparis.Id && o.Tutar==100m),It.IsAny<CancellationToken>()),Times.Once);
        }
        [Fact]
        public async Task Kayit_basarisizsa_olay_yayinlanmaz()
        {
            _yazici
                .Setup(y => y.EkleAsync(It.IsAny<Siparis>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("db yok"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => _servis.SiparisOlusturAsync("Ali", 100m));

            _yayinlayici.Verify(
                y => y.YayinlaAsync(It.IsAny<SiparisOlusturuldu>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task Gecersiz_tutarda_hic_bir_sey_cagrilmaz()
        {
            await Assert.ThrowsAsync<DomainHatasi>(() => _servis.SiparisOlusturAsync("Ali", -5m));

            _yazici.VerifyNoOtherCalls();
            _yayinlayici.VerifyNoOtherCalls();
        }
    }
    
}
