using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class RandevuAlFormu
{
    [Required(ErrorMessage = "Bir hizmet seç.")]
    public int? HizmetId { get; set; }

    [Required(ErrorMessage = "Bir hayvan seç.")]
    public int? HayvanId { get; set; }

    [Required(ErrorMessage = "Bir hekim seç.")]
    public int? HekimId { get; set; }

    [Required(ErrorMessage = "Randevu tarihini gir.")]
    public DateOnly? Tarih { get; set; }

    [Required(ErrorMessage = "Randevu saatini gir.")]
    public TimeOnly? Saat { get; set; }
    public List<UygunRandevuSaati> UygunSaatler { get; set; } = new();
}