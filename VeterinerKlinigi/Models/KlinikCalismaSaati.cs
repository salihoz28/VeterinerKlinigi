using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Models;

// Tek klinik için haftanın her günü bir kez tanımlanır.
public class KlinikCalismaSaati
{
    [Key, DatabaseGenerated(DatabaseGeneratedOption.None)]
    public DayOfWeek Gun { get; set; }
    public bool Acik { get; set; }
    public TimeOnly Acilis { get; set; }
    public TimeOnly Kapanis { get; set; }

    public bool Kapsar(TimeOnly baslangic, TimeOnly bitis) =>
        Acik && Acilis <= baslangic && baslangic < bitis && bitis <= Kapanis;
}
