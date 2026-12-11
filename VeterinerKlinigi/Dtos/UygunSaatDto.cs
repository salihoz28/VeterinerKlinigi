namespace VeterinerKlinigi.Dtos;

public class UygunSaatDto
{
    public int HekimId { get; set; }
    public string HekimAdi { get; set; } = string.Empty;
    public TimeOnly Baslangic { get; set; }
    public TimeOnly Bitis { get; set; }
}