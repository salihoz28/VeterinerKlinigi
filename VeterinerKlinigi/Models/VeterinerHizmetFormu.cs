namespace VeterinerKlinigi.Models;

public class VeterinerHizmetFormu
{
    public int HekimId { get; set; }
    public string HekimAdi { get; set; } = string.Empty;
    public List<Hizmet> Hizmetler { get; set; } = new();
    public HashSet<int> SeciliHizmetIdleri { get; set; } = new();
}