using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

[Index(nameof(KullaniciId), IsUnique = true)]
public class VeterinerHekim
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Hekimin adını ve soyadını gir.")]
    [StringLength(100, ErrorMessage = "Ad soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanını gir.")]
    [StringLength(200, ErrorMessage = "Uzmanlık alanı en fazla 200 karakter olabilir.")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    public string KullaniciId { get; set; } = string.Empty;

    public IdentityUser Kullanici { get; set; } = null!;
}