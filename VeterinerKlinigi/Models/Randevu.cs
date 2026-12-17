using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

public class Randevu
{
    public int Id { get; set; }

    public int EvcilHayvanId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public EvcilHayvan EvcilHayvan { get; set; } = null!;

    public int VeterinerHekimId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public VeterinerHekim VeterinerHekim { get; set; } = null!;

    public int HizmetId { get; set; }

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Hizmet Hizmet { get; set; } = null!;

    public DateTime BaslangicUtc { get; set; }
    public DateTime BitisUtc { get; set; }

    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }

    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

    [StringLength(2000)]
    public string? MuayeneNotu { get; set; }

    // Açık kalmış bir formun farklı bir planı onaylamasını veya değiştirmesini önler.
    public string PlanKodu() => $"{VeterinerHekimId}-{BaslangicUtc.Ticks}-{(int)Durum}";
}
