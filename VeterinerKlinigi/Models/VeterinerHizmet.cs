using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models;

[PrimaryKey(nameof(VeterinerHekimId), nameof(HizmetId))]
public class VeterinerHizmet
{
    public int VeterinerHekimId { get; set; }
    public VeterinerHekim VeterinerHekim { get; set; } = null!;

    public int HizmetId { get; set; }
    public Hizmet Hizmet { get; set; } = null!;
}