using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class VeterinerHekimlerController : Controller
{
    private readonly KlinikDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public VeterinerHekimlerController(
        KlinikDbContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var hekimler = await _context.VeterinerHekimler
            .AsNoTracking()
            .OrderBy(hekim => hekim.AdSoyad)
            .ThenBy(hekim => hekim.Id)
            .ToListAsync();

        return View(hekimler);
    }
    [HttpGet]
    public async Task<IActionResult> Duzenle([FromRoute] int id)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        var form = new VeterinerDuzenleFormu
        {
            Id = hekim.Id,
            AdSoyad = hekim.AdSoyad,
            UzmanlikAlani = hekim.UzmanlikAlani
        };

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle(
        [FromRoute] int id,
        VeterinerDuzenleFormu form)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            form.Id = hekim.Id;
            return View(form);
        }

        hekim.AdSoyad = form.AdSoyad.Trim();
        hekim.UzmanlikAlani = form.UzmanlikAlani.Trim();

        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Veteriner hekim bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Ekle()
    {
        return await EkleFormunuGoster(new VeterinerEkleFormu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ekle(VeterinerEkleFormu form)
    {
        if (!ModelState.IsValid)
        {
            return await EkleFormunuGoster(form);
        }

        var kullanici = await _userManager.FindByIdAsync(form.KullaniciId);

        if (kullanici is null)
        {
            ModelState.AddModelError(nameof(form.KullaniciId),
                "Seçilen kullanıcı hesabı bulunamadı.");

            return await EkleFormunuGoster(form);
        }

        var hekimKaydiVar = await _context.VeterinerHekimler
            .AnyAsync(hekim => hekim.KullaniciId == kullanici.Id);

        if (hekimKaydiVar)
        {
            ModelState.AddModelError(nameof(form.KullaniciId),
                "Bu hesaba bağlı bir hekim kaydı zaten var.");

            return await EkleFormunuGoster(form);
        }

        await using var islem = await _context.Database.BeginTransactionAsync();

        if (!await _userManager.IsInRoleAsync(kullanici, "Veteriner"))
        {
            var rolSonucu = await _userManager.AddToRoleAsync(kullanici, "Veteriner");

            if (!rolSonucu.Succeeded)
            {
                await islem.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Veteriner rolü atanamadı.");
                return await EkleFormunuGoster(form);
            }
        }

        var yeniHekim = new VeterinerHekim
        {
            AdSoyad = form.AdSoyad.Trim(),
            UzmanlikAlani = form.UzmanlikAlani.Trim(),
            KullaniciId = kullanici.Id
        };

        _context.VeterinerHekimler.Add(yeniHekim);
        await _context.SaveChangesAsync();
        await islem.CommitAsync();

        TempData["BasariMesaji"] = "Veteriner hekim kaydı oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> EkleFormunuGoster(VeterinerEkleFormu form)
    {
        var hesaplar = await _context.Users
            .Where(kullanici => !_context.VeterinerHekimler
                .Any(hekim => hekim.KullaniciId == kullanici.Id))
            .OrderBy(kullanici => kullanici.UserName)
            .ToListAsync();

        ViewBag.Hesaplar = new SelectList(
            hesaplar, nameof(IdentityUser.Id), nameof(IdentityUser.UserName));

        return View("Ekle", form);
    }
}