using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye")]
public class EvcilHayvanlarController : Controller
{
    private readonly KlinikDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public EvcilHayvanlarController(
        KlinikDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var hayvanlar = await _context.EvcilHayvanlar
            .AsNoTracking()
            .Where(hayvan => hayvan.SahipId == sahipId)
            .OrderBy(hayvan => hayvan.Ad)
            .ToListAsync();

        return View(hayvanlar);
    }

    [HttpGet]
    public IActionResult Ekle()
    {
        return View(new EvcilHayvanFormu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(EvcilHayvanFormu form)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        if (form.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(form.DogumTarihi),
                "Doğum tarihi gelecekte olamaz.");
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var hayvan = new EvcilHayvan
        {
            Ad = form.Ad.Trim(),
            Tur = form.Tur.Trim(),
            Irk = form.Irk.Trim(),
            DogumTarihi = form.DogumTarihi!.Value,
            Kilo = form.Kilo!.Value,
            SahipId = sahipId
        };

        _context.EvcilHayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Duzenle([FromRoute] int id)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        ViewData["HayvanId"] = hayvan.Id;

        return View(new EvcilHayvanFormu
        {
            Ad = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            DogumTarihi = hayvan.DogumTarihi,
            Kilo = hayvan.Kilo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(
        [FromRoute] int id, EvcilHayvanFormu form)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        if (form.DogumTarihi > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(form.DogumTarihi),
                "Doğum tarihi gelecekte olamaz.");
        }

        if (!ModelState.IsValid)
        {
            ViewData["HayvanId"] = hayvan.Id;
            return View(form);
        }

        hayvan.Ad = form.Ad.Trim();
        hayvan.Tur = form.Tur.Trim();
        hayvan.Irk = form.Irk.Trim();
        hayvan.DogumTarihi = form.DogumTarihi!.Value;
        hayvan.Kilo = form.Kilo!.Value;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Sil([FromRoute] int id)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        return View(hayvan);
    }

    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla([FromRoute] int id)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        _context.EvcilHayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private Task<EvcilHayvan?> SahibineAitHayvaniBul(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Task.FromResult<EvcilHayvan?>(null);
        }

        return _context.EvcilHayvanlar.SingleOrDefaultAsync(
            hayvan => hayvan.Id == id && hayvan.SahipId == sahipId);
    }
}