using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin,Veteriner")]
public class RandevuOnaylariController : Controller
{
    private readonly RandevuServisi _randevuServisi;
    private readonly UserManager<IdentityUser> _userManager;

    public RandevuOnaylariController(
        RandevuServisi randevuServisi,
        UserManager<IdentityUser> userManager)
    {
        _randevuServisi = randevuServisi;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId is null)
        {
            return Forbid();
        }

        var randevular = await _randevuServisi.BekleyenleriGetirAsync(
            kullaniciId, User.IsInRole("Admin"));

        return View(randevular);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Onayla([FromRoute] int id, [FromForm] int hekimId, [FromForm] long baslangicTik)
    {
        return KarariKaydet(id, hekimId, baslangicTik, onayla: true);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Reddet([FromRoute] int id, [FromForm] int hekimId, [FromForm] long baslangicTik)
    {
        return KarariKaydet(id, hekimId, baslangicTik, onayla: false);
    }

    private async Task<IActionResult> KarariKaydet(int id, int hekimId, long baslangicTik, bool onayla)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId is null)
        {
            return Forbid();
        }

        var kaydedildi = await _randevuServisi.KararVerAsync(
            id, kullaniciId, User.IsInRole("Admin"), onayla, hekimId, baslangicTik);

        if (!kaydedildi)
        {
            TempData["UyariMesaji"] = "Randevu değişti veya artık onay beklemiyor. Güncel listeyi kontrol et.";
        }
        else
        {
            TempData["BasariMesaji"] = onayla
                ? "Randevu onaylandı."
                : "Randevu reddedildi.";
        }

        return RedirectToAction(nameof(Index));
    }
}