using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models;

public class EvcilHayvan
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hayvanın adını gir.")]
    [StringLength(100)]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvanın türünü gir.")]
    [StringLength(50)]
    public string Tur { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hayvanın ırkını gir.")]
    [StringLength(100)]
    public string Irk { get; set; } = string.Empty;

    public DateOnly DogumTarihi { get; set; }

    public decimal Kilo { get; set; }

    public string SahipId { get; set; } = string.Empty;
    public IdentityUser Sahip { get; set; } = null!;
}