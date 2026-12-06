using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

public class VeterinerEkleFormu
{
    [Required(ErrorMessage = "Hekimin adını ve soyadını gir.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanını gir.")]
    [StringLength(200, ErrorMessage = "Uzmanlık alanı en fazla 200 karakter olabilir.")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bir kullanıcı hesabı seç.")]
    public string KullaniciId { get; set; } = string.Empty;
}