namespace SiparisLab.Application.Ortak;

// Kaçıncı sayfa, sayfada kaç kayıt. Sınır dışı değerler burada düzeltilir: kimse tek istekte tüm tabloyu isteyemez.
public record SayfaIstegi
{
    public const int VarsayilanBoyut = 10;
    public const int EnFazlaBoyut = 100;

    public SayfaIstegi(int no = 1, int boyut = VarsayilanBoyut)
    {
        No = Math.Max(no, 1);
        Boyut = boyut < 1 ? VarsayilanBoyut : Math.Min(boyut, EnFazlaBoyut);
    }

    public int No { get; }
    public int Boyut { get; }
    public int Atlanacak => (int)Math.Min((long)(No - 1) * Boyut, int.MaxValue);
}

public record Sayfa<T>(IReadOnlyList<T> Ogeler, int No, int Boyut, int ToplamKayit)
{
    // Hiç kayıt yoksa da bir (boş) sayfa vardır.
    public int ToplamSayfa => Math.Max(1, (int)Math.Ceiling(ToplamKayit / (double)Boyut));
}
