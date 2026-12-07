using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class EvcilHayvanFormu
{
    [Required(ErrorMessage = "Hayvanın adını gir.")]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvanın türünü gir.")]
    [StringLength(50)]
    public string Tur { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvanın ırkını gir.")]
    [StringLength(100)]
    public string Irk { get; set; } = string.Empty;

    [Required(ErrorMessage = "Doğum tarihini gir.")]
    public DateOnly? DogumTarihi { get; set; }

    [Required(ErrorMessage = "Kiloyu gir.")]
    [Range(typeof(decimal), "0.01", "1000", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Kilo 0,01 ile 1000 kg arasında olmalı.")]
    public decimal? Kilo { get; set; }
}