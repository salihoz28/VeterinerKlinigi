using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class IstatistikController : Controller
{
    private readonly KlinikDbContext _db;

    public IstatistikController(KlinikDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken iptal)
    {
        var bolge = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        var bugun = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, bolge).Date;
        var ay = new DateTime(bugun.Year, bugun.Month, 1);
        var ayBas = TimeZoneInfo.ConvertTimeToUtc(ay, bolge);
        var aySon = TimeZoneInfo.ConvertTimeToUtc(ay.AddMonths(1), bolge);
        var gunBas = TimeZoneInfo.ConvertTimeToUtc(bugun, bolge);
        var gunSon = TimeZoneInfo.ConvertTimeToUtc(bugun.AddDays(1), bolge);

        // Son sınır hariç tutulur. Gece yarısı başlayan kayıt sonraki güne aittir.
        var sayilar = await _db.Randevular
            .Where(r => r.BaslangicUtc >= ayBas && r.BaslangicUtc < aySon)
            .GroupBy(r => r.Durum)
            .Select(g => new {
                Durum = g.Key,
                Ay = g.Count(),
                Gun = g.Count(r => r.BaslangicUtc >= gunBas && r.BaslangicUtc < gunSon)
            }).ToListAsync(iptal);

        DurumSayisi Satir(RandevuDurumu durum, string ad)
        {
            var kayit = sayilar.FirstOrDefault(x => x.Durum == durum);
            return new DurumSayisi(ad, kayit?.Gun ?? 0, kayit?.Ay ?? 0);
        }

        return View(new KlinikOzeti(bugun, new List<DurumSayisi>
        {
            Satir(RandevuDurumu.Bekliyor, "Bekliyor"),
            Satir(RandevuDurumu.Onaylandi, "Onaylandı"),
            Satir(RandevuDurumu.Tamamlandi, "Tamamlandı"),
            Satir(RandevuDurumu.IptalEdildi, "İptal edildi"),
            Satir(RandevuDurumu.Reddedildi, "Reddedildi")
        }));
    }
}
