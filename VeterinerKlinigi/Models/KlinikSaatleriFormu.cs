namespace VeterinerKlinigi.Models;

public class KlinikSaatleriFormu
{
    public List<KlinikGunFormu> Gunler { get; set; } = new();
}

public class KlinikGunFormu
{
    public DayOfWeek? Gun { get; set; }
    public bool Acik { get; set; }
    public TimeOnly? Acilis { get; set; }
    public TimeOnly? Kapanis { get; set; }
}
