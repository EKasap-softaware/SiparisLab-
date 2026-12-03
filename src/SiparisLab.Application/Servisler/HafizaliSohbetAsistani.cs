using System.Globalization;
using System.Text;
using SiparisLab.Application.Arayuzler;

namespace SiparisLab.Application.Servisler;

// Decorator: kendisi de bir ISohbetAsistani'dir ve asıl asistanı sarar.
// Asistana uzun süreli hafıza ekler; ne asıl asistan ne de onu kullanan servis değişir.
public class HafizaliSohbetAsistani : ISohbetAsistani
{
    private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    private static readonly string[] HatirlaOnekleri = ["hatırla:", "hatirla:"];

    private readonly ISohbetAsistani _icAsistan;
    private readonly ISohbetHafizasi _hafiza;

    public HafizaliSohbetAsistani(ISohbetAsistani icAsistan, ISohbetHafizasi hafiza)
    {
        _icAsistan = icAsistan;
        _hafiza = hafiza;
    }

    // oturumId giriş yapan kullanıcının kimliğidir (SiparisliSohbetServisi sunucuda verir).
    public async Task<string> SorAsync(string mesaj, string oturumId, string? bilgi = null, CancellationToken ct = default)
    {
        var metin = mesaj.Trim();

        // Komutlar modele sorulmaz: neyin saklanacağı kesin olmalı, küçük modelin yorumuna bırakılmaz.
        // Kültür tr-TR: "HATIRLA" ile "hatırla" ancak Türkçe kuralla eşleşir (I -> ı).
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

        var notlar = await _hafiza.NotlariGetirAsync(oturumId, ct);
        return await _icAsistan.SorAsync(mesaj, oturumId, Birlestir(bilgi, notlar), ct);
    }

    private static string? Birlestir(string? bilgi, IReadOnlyList<string> notlar)
    {
        if (notlar.Count == 0)
            return bilgi;

        var metin = new StringBuilder(bilgi);
        metin.Append("\nKullanicinin hatirlamani istedigi notlar:\n");
        foreach (var not in notlar)
            metin.Append($"- {not}\n");

        return metin.ToString();
    }
}
