namespace SiparisLab.Application.Sayfalama;

public record Sayfa<T>(IReadOnlyList<T> Ogeler, int No, int Boyut, int ToplamKayit)
{
    // Hiç kayıt yoksa da bir (boş) sayfa vardır.
    public int ToplamSayfa => Math.Max(1, (int)Math.Ceiling(ToplamKayit / (double)Boyut));
}
