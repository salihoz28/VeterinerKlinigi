using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye")]
public class RandevularController : Controller
{
    private readonly KlinikDbContext _context;
    private readonly RandevuServisi _randevuServisi;
    private readonly UserManager<IdentityUser> _userManager;

    public RandevularController(
        KlinikDbContext context,
        RandevuServisi randevuServisi,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _randevuServisi = randevuServisi;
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

        var randevular = await _context.Randevular
            .AsNoTracking()
            .Where(r => r.EvcilHayvan.SahipId == sahipId)
            .Include(r => r.EvcilHayvan)
            .Include(r => r.VeterinerHekim)
            .Include(r => r.Hizmet)
            .OrderByDescending(r => r.BaslangicUtc)
            .ThenByDescending(r => r.Id)
            .ToListAsync();

        return View(randevular);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt([FromRoute] int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var iptalEdildi = await _randevuServisi.IptalEtAsync(id, sahipId);

        if (iptalEdildi)
        {
            TempData["BasariMesaji"] = "Randevun iptal edildi.";
        }
        else
        {
            TempData["UyariMesaji"] = "Bu randevu için iptal işlemi yapılamadı.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Al(int? hayvanId, int? hizmetId, DateOnly? tarih)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var form = new RandevuAlFormu
        {
            HayvanId = hayvanId,
            HizmetId = hizmetId,
            Tarih = tarih
        };

        return await FormuGoster(form, sahipId);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Al(RandevuAlFormu form)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            return await FormuGoster(form, sahipId);
        }

        var sonuc = await _randevuServisi.OlusturAsync(
            sahipId,
            form.HayvanId!.Value,
            form.HekimId!.Value,
            form.HizmetId!.Value,
            form.Tarih!.Value,
            form.Saat!.Value);

        if (sonuc.Hata is not null)
        {
            ModelState.AddModelError(string.Empty, sonuc.Hata);
            return await FormuGoster(form, sahipId);
        }

        TempData["BasariMesaji"] =
            $"{sonuc.RandevuId} numaralı randevun oluşturuldu. Durumu: Bekliyor.";

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> FormuGoster(
    RandevuAlFormu form, string sahipId)
    {
        var hizmetler = await _context.Hizmetler
            .OrderBy(h => h.Ad)
            .Select(h => new { h.Id, h.Ad })
            .ToListAsync();

        var hayvanlar = await _context.EvcilHayvanlar
            .Where(h => h.SahipId == sahipId)
            .OrderBy(h => h.Ad)
            .Select(h => new { h.Id, h.Ad })
            .ToListAsync();

        ViewBag.Hizmetler = new SelectList(hizmetler, "Id", "Ad", form.HizmetId);
        ViewBag.Hayvanlar = new SelectList(hayvanlar, "Id", "Ad", form.HayvanId);
        ViewBag.HayvanVar = hayvanlar.Count > 0;

        if (form.HayvanId.HasValue && form.HizmetId.HasValue && form.Tarih.HasValue)
        {
            form.UygunSaatler = await _randevuServisi.UygunSaatleriGetirAsync(
                sahipId, form.HayvanId.Value, form.HizmetId.Value, form.Tarih.Value);
        }

        return View("Al", form);
    }
}