using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models;

// Kimlik ve roller sadece sunucudan okunur. Her POST yalnızca kendi formunu alır.
public class HesabimSayfasi
{
    public string Sekme { get; set; } = "profil";
    public string Baslik { get; set; } = "";
    public string EpostaAdresi { get; set; } = "";
    public string? EpostaKilidi { get; set; }
    public string ParolaKurali { get; set; } = "";
    public IList<string> Roller { get; set; } = new List<string>();
    public HesapProfilFormu Profil { get; set; } = new();
    public HesapEpostaFormu Eposta { get; set; } = new();
    public HesapParolaFormu Parola { get; set; } = new();
}

public class HesapProfilFormu
{
    [Display(Name = "Görünen ad")]
    [StringLength(80, ErrorMessage = "Görünen ad en fazla 80 karakter olabilir.")]
    public string? GorunenAd { get; set; }

    [Display(Name = "Telefon numarası")]
    [StringLength(32, ErrorMessage = "Telefon numarası çok uzun.")]
    [RegularExpression(@"^\+?(?:[0-9][ ()-]*){6,14}[0-9]$",
        ErrorMessage = "7 ile 15 rakam gir. Örneğin 0532 123 45 67.")]
    public string? Telefon { get; set; }

    [Display(Name = "Mevcut parola")]
    [Required(ErrorMessage = "Değişiklikleri kaydetmek için mevcut parolanı gir.")]
    [DataType(DataType.Password)]
    public string MevcutParola { get; set; } = "";
}

public class HesapEpostaFormu
{
    [Display(Name = "Yeni e-posta adresi")]
    [Required(ErrorMessage = "Yeni e-posta adresini gir.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")]
    [StringLength(256, ErrorMessage = "Adres en fazla 256 karakter olabilir.")]
    public string YeniEposta { get; set; } = "";

    [Display(Name = "Yeni e-posta adresi (tekrar)")]
    [Required(ErrorMessage = "Yeni adresini tekrar gir.")]
    [Compare(nameof(YeniEposta), ErrorMessage = "E-posta adresleri eşleşmiyor.")]
    public string EpostaTekrar { get; set; } = "";

    [Display(Name = "Mevcut parola")]
    [Required(ErrorMessage = "Mevcut parolanı gir.")]
    [DataType(DataType.Password)]
    public string MevcutParola { get; set; } = "";
}

public class HesapParolaFormu
{
    [Display(Name = "Mevcut parola")]
    [Required(ErrorMessage = "Mevcut parolanı gir.")]
    [DataType(DataType.Password)]
    public string MevcutParola { get; set; } = "";

    [Display(Name = "Yeni parola")]
    [Required(ErrorMessage = "Yeni parolanı gir.")]
    [DataType(DataType.Password)]
    public string YeniParola { get; set; } = "";

    [Display(Name = "Yeni parola (tekrar)")]
    [Required(ErrorMessage = "Yeni parolanı tekrar gir.")]
    [DataType(DataType.Password)]
    [Compare(nameof(YeniParola), ErrorMessage = "Yeni parolalar eşleşmiyor.")]
    public string ParolaTekrar { get; set; } = "";
}
