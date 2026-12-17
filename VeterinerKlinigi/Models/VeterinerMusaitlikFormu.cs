using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class VeterinerMusaitlikFormu
{
    public Dictionary<DayOfWeek, KlinikCalismaSaati> KlinikSaatleri { get; set; } = new();
    public int HekimId { get; set; }
    public string HekimAdi { get; set; } = string.Empty;
    public List<VeterinerMusaitlik> Araliklar { get; set; } = new();

    [Required(ErrorMessage = "Bir gün seç.")]
    [EnumDataType(typeof(DayOfWeek), ErrorMessage = "Geçerli bir gün seç.")]
    public DayOfWeek? Gun { get; set; }

    [Required(ErrorMessage = "Başlangıç saatini gir.")]
    public TimeOnly? BaslangicSaati { get; set; }

    [Required(ErrorMessage = "Bitiş saatini gir.")]
    public TimeOnly? BitisSaati { get; set; }
}
