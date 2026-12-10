using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Veteriner")]
public class MuayenelerController : Controller
{
    private readonly RandevuServisi _randevuServisi;
    private readonly UserManager<IdentityUser> _userManager;

    public MuayenelerController(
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

        var muayeneler = await _randevuServisi.MuayeneleriGetirAsync(kullaniciId);
        return View(muayeneler);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(
        [FromRoute] int id, [FromForm] string? muayeneNotu)
    {
        var kullaniciId = _userManager.GetUserId(User);

        if (kullaniciId is null)
        {
            return Forbid();
        }

        var hata = await _randevuServisi.MuayeneyiTamamlaAsync(
            id, kullaniciId, muayeneNotu);

        if (hata is not null)
        {
            TempData["UyariMesaji"] = hata;
        }
        else
        {
            TempData["BasariMesaji"] = "Muayene notu kaydedildi ve randevu tamamlandı.";
        }

        return RedirectToAction(nameof(Index));
    }
}