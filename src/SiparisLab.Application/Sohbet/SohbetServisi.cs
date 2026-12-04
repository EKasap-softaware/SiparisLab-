using System.Globalization;
using System.Text;
using SiparisLab.Application.Siparisler.Dtolar;
using SiparisLab.Application.Siparisler.Sorgular.SiparisleriListele;
using SiparisLab.Application.Soyutlamalar;
using SiparisLab.Domain.Siparisler;

namespace SiparisLab.Application.Sohbet;

// Sohbet kutusundan gelen mesaj: "hatırla:" ve "unut" komutları burada,
// diğer sorular sipariş özeti ve notlarla birlikte Langflow'a gider.
public class SohbetServisi
{
    private const int ListelenecekSayi = 20;
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly string[] HatirlaOnekleri = ["hatırla:", "hatirla:"];

    private readonly SiparisleriListeleHandler _siparisler;
    private readonly IAktifKullanici _kullanici;
    private readonly ISohbetAsistani _asistan;
    private readonly ISohbetHafizasi _hafiza;

    public SohbetServisi(
        SiparisleriListeleHandler siparisler, IAktifKullanici kullanici, ISohbetAsistani asistan, ISohbetHafizasi hafiza)
    {
        _siparisler = siparisler;
        _kullanici = kullanici;
        _asistan = asistan;
        _hafiza = hafiza;
    }

    public async Task<string> SorAsync(string mesaj, CancellationToken ct = default)
    {
        // Oturum kimliği dışarıdan alınmaz: herkes yalnızca kendi sohbet geçmişini görür.
        var oturumId = _kullanici.GirisYapmisId();
        var metin = mesaj.Trim();

        // Komutlar modele sorulmaz. Kültür tr-TR: "HATIRLA" ile "hatırla" ancak Türkçe kuralla eşleşir (I -> ı).
        var onek = HatirlaOnekleri.FirstOrDefault(o => metin.StartsWith(o, true, Turkce));
        if (onek is not null)
        {
            var not = metin[onek.Length..].Trim();
            if (not.Length == 0)
                return "Neyi hatırlamamı istersin? Örnek: hatırla: kapıya bırakılsın";

            await _hafiza.NotEkleAsync(oturumId, not, ct);
            return "Tamam, bunu hatırlayacağım.";
        }

        if (string.Compare(metin, "unut", Turkce, CompareOptions.IgnoreCase) == 0)
        {
            await _hafiza.HepsiniSilAsync(oturumId, ct);
            return "Notlarını ve sohbet geçmişini sildim.";
        }

        var siparisler = await _siparisler.IsleAsync(new SiparisleriListeleSorgusu(), ct);
        var notlar = await _hafiza.NotlariGetirAsync(oturumId, ct);
        return await _asistan.SorAsync(mesaj, oturumId, Ozetle(siparisler) + NotlariYaz(notlar), ct);
    }

    // Sayma ve toplama burada yapılır: küçük modeller hesapta sık hata yapar.
    private string Ozetle(List<SiparisDto> siparisler)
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

    private static string NotlariYaz(IReadOnlyList<string> notlar)
        => notlar.Count == 0
            ? ""
            : "\nKullanicinin hatirlamani istedigi notlar:\n" + string.Concat(notlar.Select(n => $"- {n}\n"));

    private static void Satir(StringBuilder metin, List<SiparisDto> siparisler, SiparisDurumu durum, string baslik)
    {
        var secilen = siparisler.Where(s => s.Durum == durum).ToList();
        metin.Append($"{baslik}: {secilen.Count} adet, hepsinin toplami {Para(secilen.Sum(s => s.Tutar))}\n");
    }

    private static string Para(decimal tutar) => tutar.ToString("N2", Turkce) + " TL";
}
