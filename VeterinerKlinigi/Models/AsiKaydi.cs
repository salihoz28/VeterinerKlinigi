using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class AsiKaydi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Aşının adını gir.")]
    [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir.")]
    public string AsiAdi { get; set; } = string.Empty;

    public DateOnly UygulamaTarihi { get; set; }

    public DateOnly? SonrakiDozTarihi { get; set; }

    public int EvcilHayvanId { get; set; }
    public EvcilHayvan EvcilHayvan { get; set; } = null!;
}