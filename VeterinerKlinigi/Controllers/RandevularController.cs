using System.Globalization;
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

    [HttpGet]
    public async Task<IActionResult> Duzenle([FromRoute] int id, [FromQuery] DateOnly? tarih)
    {
        var sahipId = _userManager.GetUserId(User);
        if (sahipId is null) return Forbid();

        return await DuzenlemeFormu(id, sahipId, tarih);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Duzenle([FromRoute] int id, [FromForm] DateOnly? tarih,
        [FromForm] string? secim, [FromForm] string? planKodu)
    {
        var sahipId = _userManager.GetUserId(User);
        if (sahipId is null) return Forbid();

        var parcalar = (secim ?? "").Split('|');
        if (!ModelState.IsValid || tarih is null || string.IsNullOrWhiteSpace(planKodu) ||
            parcalar.Length != 2 || !int.TryParse(parcalar[0], out var hekimId) || hekimId <= 0 ||
            !TimeOnly.TryParseExact(parcalar[1], "HH:mm", CultureInfo.InvariantCulture,
                                    DateTimeStyles.None, out var saat))
        {
            ModelState.AddModelError("", "Tarih, hekim ve saat seçimini kontrol et.");
            return await DuzenlemeFormu(id, sahipId, tarih);
        }

        var sonuc = await _randevuServisi.DuzenleAsync(
            sahipId, id, hekimId, tarih.Value, saat, planKodu);

        if (sonuc.Hata is not null)
        {
            ModelState.AddModelError("", sonuc.Hata);
            return await DuzenlemeFormu(id, sahipId, tarih);
        }

        TempData["BasariMesaji"] = "Randevun güncellendi ve yeniden onaya gönderildi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> DuzenlemeFormu(int id, string sahipId, DateOnly? tarih)
    {
        var kayit = await _randevuServisi.DuzenlenecekRandevuyuGetirAsync(id, sahipId);
        if (kayit is null) return NotFound();

        var dilim = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        var onceki = TimeZoneInfo.ConvertTimeFromUtc(kayit.BaslangicUtc, dilim);
        var gun = tarih ?? DateOnly.FromDateTime(onceki);
        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(
            sahipId, kayit.EvcilHayvanId, kayit.HizmetId, gun, kayit.Id);

        if (gun == DateOnly.FromDateTime(onceki))
        {
            saatler.RemoveAll(s => s.HekimId == kayit.VeterinerHekimId &&
                                   s.Baslangic == TimeOnly.FromDateTime(onceki));
        }

        return View("Duzenle", new RandevuDuzenleFormu
        {
            Randevu = kayit, Tarih = gun, Saatler = saatler
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Sil([FromRoute] int id, [FromForm] bool onay)
    {
        var sahipId = _userManager.GetUserId(User);
        if (sahipId is null) return Forbid();

        if (onay && await _randevuServisi.SilAsync(id, sahipId))
            TempData["BasariMesaji"] = "Randevu kaydı silindi.";
        else
            TempData["UyariMesaji"] = "Bu randevu silinemedi. Yalnızca iptal edilen veya reddedilen kaydı onaylayarak silebilirsin.";

        return RedirectToAction(nameof(Index));
    }
}
