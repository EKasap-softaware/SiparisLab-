namespace SiparisLab.Application.Servisler;

public class YenidenDenemeAyarlari
{
    public int DenemeSayisi { get; set; } = 3;

    // Her denemeden sonra bekleme katlanır: Bekleme, 2 x Bekleme, 4 x Bekleme...
    public TimeSpan Bekleme { get; set; } = TimeSpan.FromSeconds(1);
}
