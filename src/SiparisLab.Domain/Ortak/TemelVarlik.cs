namespace SiparisLab.Domain.Ortak;

// Kimliği olan her varlığın ortak tabanı.
public abstract class TemelVarlik
{
    private readonly List<IDomainOlayi> _olaylar = [];

    public Guid Id { get; protected set; }

    // Henüz kaydedilmemiş olaylar.
    public IReadOnlyList<IDomainOlayi> Olaylar => _olaylar;

    protected void OlayEkle(IDomainOlayi olay) => _olaylar.Add(olay);

    public void OlaylariTemizle() => _olaylar.Clear();
}
