using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class Hizmet
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hizmet adını girin.")]
    [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
    public string Ad { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Süre en az 1 dakika olmalıdır.")]
    public int SureDakika { get; set; }

    [Range(typeof(decimal), "0", "999999999999999999", ParseLimitsInInvariantCulture = true,
        ErrorMessage = "Geçerli ve negatif olmayan bir ücret girin.")]
    public decimal Ucret { get; set; }
}