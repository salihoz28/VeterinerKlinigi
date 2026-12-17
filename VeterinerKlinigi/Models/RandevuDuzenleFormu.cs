namespace VeterinerKlinigi.Models;

public class RandevuDuzenleFormu
{
    public Randevu Randevu { get; set; } = null!;
    public DateOnly Tarih { get; set; }
    public List<UygunRandevuSaati> Saatler { get; set; } = new();
}
