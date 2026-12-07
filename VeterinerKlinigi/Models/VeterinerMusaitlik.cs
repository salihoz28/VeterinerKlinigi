namespace VeterinerKlinigi.Models;

public class VeterinerMusaitlik
{
    public int Id { get; set; }

    public int VeterinerHekimId { get; set; }
    public VeterinerHekim VeterinerHekim { get; set; } = null!;

    public DayOfWeek Gun { get; set; }
    public TimeOnly BaslangicSaati { get; set; }
    public TimeOnly BitisSaati { get; set; }
}