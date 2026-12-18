namespace VeterinerKlinigi.Models;

public record KlinikOzeti(DateTime Bugun, List<DurumSayisi> Satirlar);
public record DurumSayisi(string Ad, int Gun, int Ay);
