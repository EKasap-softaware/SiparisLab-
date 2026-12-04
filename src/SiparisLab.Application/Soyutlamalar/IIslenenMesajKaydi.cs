namespace SiparisLab.Application.Soyutlamalar;

// Aynı mesaj ikinci kez gelirse işi tekrarlamamak için tutulan kayıt.
public interface IIslenenMesajKaydi
{
    Task<bool> IslendiMiAsync(string anahtar, CancellationToken ct = default);
    Task IsaretleAsync(string anahtar, CancellationToken ct = default);
}
