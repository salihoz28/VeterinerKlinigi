namespace VeterinerKlinigi.Dtos;

public class AsiTakvimiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateOnly UygulamaTarihi { get; set; }
    public DateOnly? SonrakiDozTarihi { get; set; }
}