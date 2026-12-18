using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.ViewComponents;

public record AsiHatirlatmaSatiri(int HayvanId, string Hayvan, string Asi,
    DateOnly Tarih, int KalanGun);

public class AsiHatirlatmaViewComponent : ViewComponent
{
    private const int UyariSuresi = 7;
    private readonly KlinikDbContext _db;
    private readonly UserManager<IdentityUser> _uyeler;

    public AsiHatirlatmaViewComponent(KlinikDbContext db, UserManager<IdentityUser> uyeler)
    {
        _db = db;
        _uyeler = uyeler;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var kullanici = HttpContext.User;
        var sahipId = _uyeler.GetUserId(kullanici);
        if (!kullanici.IsInRole("Üye") || string.IsNullOrEmpty(sahipId))
            return Content(string.Empty);

        var bolge = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        var bugun = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, bolge));
        var kultur = CultureInfo.GetCultureInfo("tr-TR");

        var kayitlar = await _db.AsiKayitlari.AsNoTracking()
            .Where(a => a.EvcilHayvan.SahipId == sahipId && a.UygulamaTarihi <= bugun)
            .Select(a => new { a.Id, a.EvcilHayvanId, Hayvan = a.EvcilHayvan.Ad,
                a.AsiAdi, a.UygulamaTarihi, a.SonrakiDozTarihi })
            .ToListAsync(HttpContext.RequestAborted);

        // Önce son uygulamayı bul. Yeni kayıtta tarih boşsa eski uyarı da kalkar.
        var satirlar = new List<AsiHatirlatmaSatiri>();
        foreach (var grup in kayitlar.GroupBy(a => new {
            a.EvcilHayvanId, Ad = a.AsiAdi.Trim().ToUpper(kultur) }))
        {
            var son = grup.OrderByDescending(a => a.UygulamaTarihi)
                .ThenByDescending(a => a.Id).First();
            if (son.SonrakiDozTarihi is not DateOnly tarih)
                continue;

            int kalan = tarih.DayNumber - bugun.DayNumber;
            if (kalan <= UyariSuresi)
                satirlar.Add(new AsiHatirlatmaSatiri(son.EvcilHayvanId,
                    son.Hayvan, son.AsiAdi, tarih, kalan));
        }

        if (satirlar.Count == 0)
            return Content(string.Empty);

        return View(satirlar.OrderBy(s => s.Tarih).ThenBy(s => s.Hayvan)
            .ThenBy(s => s.Asi).ToList());
    }
}
