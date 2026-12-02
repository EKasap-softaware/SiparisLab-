using System.Globalization;
using System.Text;
using SiparisLab.Application.Arayuzler;
using SiparisLab.Application.Yetki;
using SiparisLab.Domain;

namespace SiparisLab.Application.Servisler;

// Soruyu, soran kişinin görebildiği siparişlerin özetiyle birlikte asistana iletir.
// Yetki kuralı burada tekrar yazılmaz: liste SiparisSorguServisi'nden gelir (müşteri yalnızca kendininkini görür).
public class SiparisliSohbetServisi
{
    private const int ListelenecekSayi = 20;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    private readonly SiparisSorguServisi _sorgu;
    private readonly IAktifKullanici _kullanici;
    private readonly ISohbetAsistani _asistan;

    public SiparisliSohbetServisi(SiparisSorguServisi sorgu, IAktifKullanici kullanici, ISohbetAsistani asistan)
    {
        _sorgu = sorgu;
        _kullanici = kullanici;
        _asistan = asistan;
    }

    public async Task<string> SorAsync(string mesaj, CancellationToken ct = default)
    {
        // Oturum kimliği dışarıdan alınmaz: herkes yalnızca kendi sohbet geçmişini görür.
        var oturumId = _kullanici.GirisYapmisId();
        var siparisler = await _sorgu.ListeleAsync(ct: ct);
        return await _asistan.SorAsync(mesaj, oturumId, Ozetle(siparisler), ct);
    }

    // Sayma ve toplama burada yapılır: küçük modeller hesapta sık hata yapar.
    private string Ozetle(List<Siparis> siparisler)
    {
        var metin = new StringBuilder();
        metin.Append(_kullanici.AdminMi
            ? "Soran kisi yonetici. Asagidakiler TUM musterilerin siparisleri.\n"
            : "Asagidakiler soran kisinin kendi siparisleri.\n");
        metin.Append("Siparis sorularini yalnizca bu bilgiye gore yanitla, listede olmayani uydurma. Duz metin yaz, yildiz isareti kullanma.\n");
        metin.Append($"Toplam siparis sayisi: {siparisler.Count}\n");

        Satir(metin, siparisler, SiparisDurumu.Yeni, "Yeni (odeme bekliyor)");
        Satir(metin, siparisler, SiparisDurumu.Odendi, "Odendi");
        Satir(metin, siparisler, SiparisDurumu.Iptal, "Iptal");

        if (siparisler.Count > 0)
            metin.Append($"En yeni {Math.Min(siparisler.Count, ListelenecekSayi)} siparis:\n");

        foreach (var s in siparisler.Take(ListelenecekSayi))
        {
            var sahip = _kullanici.AdminMi ? $", musteri: {s.MusteriAdi}" : "";
            metin.Append($"- no {s.Id.ToString()[..8]}, {Para(s.Tutar)}, durum: {s.Durum}, " +
                         $"tarih: {s.OlusturmaTarihi.ToString("dd.MM.yyyy", Turkce)}{sahip}\n");
        }

        return metin.ToString();
    }

    private static void Satir(StringBuilder metin, List<Siparis> siparisler, SiparisDurumu durum, string baslik)
    {
        var secilen = siparisler.Where(s => s.Durum == durum).ToList();
        metin.Append($"{baslik}: {secilen.Count} adet, hepsinin toplami {Para(secilen.Sum(s => s.Tutar))}\n");
    }

    private static string Para(decimal tutar) => tutar.ToString("N2", Turkce) + " TL";
}
