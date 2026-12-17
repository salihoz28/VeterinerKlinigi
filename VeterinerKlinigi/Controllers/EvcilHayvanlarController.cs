using Npgsql;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye")]
public class EvcilHayvanlarController : Controller
{
    private readonly KlinikDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly AsiTakvimiServisi _asiTakvimiServisi;

    public EvcilHayvanlarController(
        KlinikDbContext context,
        UserManager<IdentityUser> userManager,
        AsiTakvimiServisi asiTakvimiServisi)
    {
        _context = context;
        _userManager = userManager;
        _asiTakvimiServisi = asiTakvimiServisi;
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

        if (await _context.Randevular.AnyAsync(r => r.EvcilHayvanId == id))
        {
            ModelState.AddModelError("", "Bu hayvana bağlı randevu var. Geçmişini korumak için hayvan kaydı silinemez.");
            return View("Sil", hayvan);
        }

        _context.EvcilHayvanlar.Remove(hayvan);
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException hata) when (hata.GetBaseException() is PostgresException
               { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            ModelState.AddModelError("", "Bu kayıt başka bir işlemde kullanılıyor. Silinemedi.");
            return View("Sil", hayvan);
        }

        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> AsiEkle([FromRoute] int id)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        ViewData["HayvanId"] = hayvan.Id;
        ViewData["HayvanAdi"] = hayvan.Ad;

        return View(new AsiKaydiFormu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiEkle([FromRoute] int id, AsiKaydiFormu form)
    {
        var hayvan = await SahibineAitHayvaniBul(id);

        if (hayvan is null)
        {
            return NotFound();
        }

        AsiTarihleriniDogrula(form);

        if (!ModelState.IsValid)
        {
            ViewData["HayvanId"] = hayvan.Id;
            ViewData["HayvanAdi"] = hayvan.Ad;

            return View(form);
        }

        var kayit = new AsiKaydi
        {
            AsiAdi = form.AsiAdi.Trim(),
            UygulamaTarihi = form.UygulamaTarihi!.Value,
            SonrakiDozTarihi = form.SonrakiDozTarihi,
            EvcilHayvanId = hayvan.Id
        };

        _context.AsiKayitlari.Add(kayit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(AsiGecmisi), new { id = hayvan.Id });
    }
    private void AsiTarihleriniDogrula(AsiKaydiFormu form)
    {
        if (form.UygulamaTarihi is not DateOnly uygulamaTarihi)
        {
            return;
        }

        if (uygulamaTarihi > DateOnly.FromDateTime(DateTime.Today))
        {
            ModelState.AddModelError(nameof(form.UygulamaTarihi),
                "Uygulama tarihi gelecekte olamaz.");
        }

        if (form.SonrakiDozTarihi is DateOnly sonrakiDozTarihi &&
            sonrakiDozTarihi <= uygulamaTarihi)
        {
            ModelState.AddModelError(nameof(form.SonrakiDozTarihi),
                "Sonraki doz tarihi uygulama tarihinden sonra olmalı.");
        }
    }
    [HttpGet]
    public async Task<IActionResult> AsiGecmisi([FromRoute] int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var sonuc = await _asiTakvimiServisi.GetirAsync(sahipId, id);

        if (sonuc is null)
        {
            return NotFound();
        }

        ViewData["HayvanId"] = id;
        ViewData["HayvanAdi"] = sonuc.Value.HayvanAdi;

        return View(sonuc.Value.Kayitlar);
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
    [HttpGet]
    public async Task<IActionResult> AsiDuzenle([FromRoute] int id)
    {
        var kayit = await SahibineAitAsiKaydiniBul(id);

        if (kayit is null)
        {
            return NotFound();
        }

        return AsiDuzenlemeFormunuGoster(kayit, new AsiKaydiFormu
        {
            AsiAdi = kayit.AsiAdi,
            UygulamaTarihi = kayit.UygulamaTarihi,
            SonrakiDozTarihi = kayit.SonrakiDozTarihi
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiDuzenle([FromRoute] int id, AsiKaydiFormu form)
    {
        var kayit = await SahibineAitAsiKaydiniBul(id);

        if (kayit is null)
        {
            return NotFound();
        }

        AsiTarihleriniDogrula(form);

        if (!ModelState.IsValid)
        {
            return AsiDuzenlemeFormunuGoster(kayit, form);
        }

        kayit.AsiAdi = form.AsiAdi.Trim();
        kayit.UygulamaTarihi = form.UygulamaTarihi!.Value;
        kayit.SonrakiDozTarihi = form.SonrakiDozTarihi;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(AsiGecmisi), new { id = kayit.EvcilHayvanId });
    }

    [HttpGet]
    public async Task<IActionResult> AsiSil([FromRoute] int id)
    {
        var kayit = await SahibineAitAsiKaydiniBul(id);

        if (kayit is null)
        {
            return NotFound();
        }

        return View(kayit);
    }

    [HttpPost]
    [ActionName("AsiSil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiSilOnayla([FromRoute] int id)
    {
        var kayit = await SahibineAitAsiKaydiniBul(id);

        if (kayit is null)
        {
            return NotFound();
        }

        var hayvanId = kayit.EvcilHayvanId;

        _context.AsiKayitlari.Remove(kayit);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(AsiGecmisi), new { id = hayvanId });
    }

    private IActionResult AsiDuzenlemeFormunuGoster(AsiKaydi kayit, AsiKaydiFormu form)
    {
        ViewData["AsiKaydiId"] = kayit.Id;
        ViewData["HayvanId"] = kayit.EvcilHayvanId;
        ViewData["HayvanAdi"] = kayit.EvcilHayvan.Ad;

        return View("AsiDuzenle", form);
    }

    private Task<AsiKaydi?> SahibineAitAsiKaydiniBul(int id)
    {
        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Task.FromResult<AsiKaydi?>(null);
        }

        return _context.AsiKayitlari
            .Include(kayit => kayit.EvcilHayvan)
            .SingleOrDefaultAsync(kayit =>
                kayit.Id == id && kayit.EvcilHayvan.SahipId == sahipId);
    }
}