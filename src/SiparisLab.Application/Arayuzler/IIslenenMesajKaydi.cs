namespace SiparisLab.Application.Arayuzler;

// Idempotency: hangi işin yapıldığını hatırlar; aynı mesaj yeniden gelirse iş tekrarlanmaz.
public interface IIslenenMesajKaydi
{
    Task<bool> IslendiMiAsync(string anahtar, CancellationToken ct = default);

    Task IsaretleAsync(string anahtar, CancellationToken ct = default);
}
