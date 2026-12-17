using Npgsql;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

public class HizmetlerController : Controller
{
    private readonly KlinikDbContext _context;

    public HizmetlerController(KlinikDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var hizmetler = await _context.Hizmetler
            .OrderBy(hizmet => hizmet.Id)
            .ToListAsync();

        return View(hizmetler);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Ekle()
    {
        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(
        [Bind("Ad,SureDakika,Ucret")] Hizmet hizmet)
    {
        if (!ModelState.IsValid)
        {
            return View(hizmet);
        }

        _context.Hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Duzenle(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet is null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(
        [FromRoute] int id,
        [Bind("Ad,SureDakika,Ucret")] Hizmet form)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            form.Id = hizmet.Id;
            return View(form);
        }

        hizmet.Ad = form.Ad;
        hizmet.SureDakika = form.SureDakika;
        hizmet.Ucret = form.Ucret;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Sil(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet is null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla([FromRoute] int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet is null)
        {
            return NotFound();
        }

        if (await _context.Randevular.AnyAsync(r => r.HizmetId == id))
        {
            ModelState.AddModelError("", "Bu hizmetin randevu kaydı var. Randevu geçmişini korumak için hizmet silinemez.");
            return View("Sil", hizmet);
        }

        _context.Hizmetler.Remove(hizmet);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException hata) when (hata.GetBaseException() is PostgresException
               { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            ModelState.AddModelError("", "Bu kayıt başka bir işlemde kullanılıyor. Silinemedi.");
            return View("Sil", hizmet);
        }

        return RedirectToAction(nameof(Index));
    }
}