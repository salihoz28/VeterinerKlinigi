using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using Npgsql;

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
    public async Task<IActionResult> Sil([FromRoute] int id)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        return View(hekim);
    }

    [HttpPost]
    [ActionName("Sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SilOnayla([FromRoute] int id)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        if (await _context.Randevular.AnyAsync(r => r.VeterinerHekimId == id))
        {
            ModelState.AddModelError("", "Bu hekime bağlı randevu var. Randevu geçmişini korumak için hekim kaydı silinemez.");
            return View("Sil", hekim);
        }

        var kullanici = await _userManager.FindByIdAsync(hekim.KullaniciId);

        if (kullanici is null)
        {
            return NotFound();
        }

        await using var islem = await _context.Database.BeginTransactionAsync();

        if (await _userManager.IsInRoleAsync(kullanici, "Veteriner"))
        {
            var sonuc = await _userManager.RemoveFromRoleAsync(kullanici, "Veteriner");

            if (!sonuc.Succeeded)
            {
                await islem.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Veteriner rolü kaldırılamadı.");
                return View("Sil", hekim);
            }
        }

        _context.VeterinerHekimler.Remove(hekim);
        try
        {
            await _context.SaveChangesAsync();
            await islem.CommitAsync();
        }
        catch (DbUpdateException hata) when (hata.GetBaseException() is PostgresException
               { SqlState: PostgresErrorCodes.ForeignKeyViolation })
        {
            await islem.RollbackAsync();
            ModelState.AddModelError("", "Bu kayıt başka bir işlemde kullanılıyor. Silinemedi.");
            return View("Sil", hekim);
        }

        TempData["BasariMesaji"] = "Veteriner hekim kaydı silindi.";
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

    [HttpGet]
    public async Task<IActionResult> HizmetleriSec([FromRoute] int id)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        var hizmetler = await _context.Hizmetler
            .AsNoTracking()
            .OrderBy(hizmet => hizmet.Ad)
            .ToListAsync();

        var seciliIdler = await _context.VeterinerHizmetleri
            .Where(atama => atama.VeterinerHekimId == id)
            .Select(atama => atama.HizmetId)
            .ToListAsync();

        return View("HizmetleriSec", new VeterinerHizmetFormu
        {
            HekimId = hekim.Id,
            HekimAdi = hekim.AdSoyad,
            Hizmetler = hizmetler,
            SeciliHizmetIdleri = seciliIdler.ToHashSet()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> HizmetleriSec(
        [FromRoute] int id,
        [FromForm] int[]? seciliHizmetIdleri)
    {
        if (!await _context.VeterinerHekimler.AnyAsync(hekim => hekim.Id == id))
        {
            return NotFound();
        }

        var seciliIdler = (seciliHizmetIdleri ?? Array.Empty<int>()).ToHashSet();

        var gecerliHizmetSayisi = await _context.Hizmetler
            .CountAsync(hizmet => seciliIdler.Contains(hizmet.Id));

        if (!ModelState.IsValid || gecerliHizmetSayisi != seciliIdler.Count)
        {
            ModelState.AddModelError(string.Empty,
                "Hizmet listesi değişmiş veya geçersiz bir seçim gönderilmiş. Tekrar seçip kaydet.");

            return await HizmetleriSec(id);
        }

        var mevcutAtamalar = await _context.VeterinerHizmetleri
            .Where(atama => atama.VeterinerHekimId == id)
            .ToListAsync();

        var mevcutIdler = mevcutAtamalar
            .Select(atama => atama.HizmetId)
            .ToHashSet();

        _context.VeterinerHizmetleri.RemoveRange(
            mevcutAtamalar.Where(atama => !seciliIdler.Contains(atama.HizmetId)));

        foreach (var hizmetId in seciliIdler.Except(mevcutIdler))
        {
            _context.VeterinerHizmetleri.Add(new VeterinerHizmet
            {
                VeterinerHekimId = id,
                HizmetId = hizmetId
            });
        }

        await _context.SaveChangesAsync();

        TempData["BasariMesaji"] = "Hekimin hizmetleri güncellendi.";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Musaitlik([FromRoute] int id)
    {
        return await MusaitlikFormunuGoster(id, new VeterinerMusaitlikFormu());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Musaitlik(
        [FromRoute] int id,
        [Bind("Gun,BaslangicSaati,BitisSaati")] VeterinerMusaitlikFormu form)
    {
        if (!ModelState.IsValid)
        {
            return await MusaitlikFormunuGoster(id, form);
        }

        var gun = form.Gun!.Value;
        var baslangic = form.BaslangicSaati!.Value;
        var bitis = form.BitisSaati!.Value;

        if (bitis <= baslangic)
        {
            ModelState.AddModelError(nameof(form.BitisSaati),
                "Bitiş saati başlangıçtan sonra olmalı.");

            return await MusaitlikFormunuGoster(id, form);
        }

        try
        {
            await using var islem = await _context.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            if (!await _context.VeterinerHekimler.AnyAsync(hekim => hekim.Id == id))
            {
                return NotFound();
            }

            var klinik = await _context.KlinikCalismaSaatleri.AsNoTracking()
                .SingleOrDefaultAsync(k => k.Gun == gun);

            if (klinik is null || !klinik.Acik)
            {
                ModelState.AddModelError(nameof(form.Gun),
                    "Klinik bu gün kapalı veya çalışma saatleri tanımlanmamış.");
                return await MusaitlikFormunuGoster(id, form);
            }

            if (!klinik.Kapsar(baslangic, bitis))
            {
                ModelState.AddModelError(string.Empty,
                    $"Müsaitlik klinik saatleri içinde olmalı ({klinik.Acilis:HH:mm} – {klinik.Kapanis:HH:mm}).");
                return await MusaitlikFormunuGoster(id, form);
            }

            var cakismaVar = await _context.VeterinerMusaitlikleri.AnyAsync(aralik =>
                aralik.VeterinerHekimId == id &&
                aralik.Gun == gun &&
                aralik.BaslangicSaati < bitis &&
                baslangic < aralik.BitisSaati);

            if (!cakismaVar)
            {
                _context.VeterinerMusaitlikleri.Add(new VeterinerMusaitlik
                {
                    VeterinerHekimId = id,
                    Gun = gun,
                    BaslangicSaati = baslangic,
                    BitisSaati = bitis
                });

                await _context.SaveChangesAsync();
                await islem.CommitAsync();

                return RedirectToAction(nameof(Musaitlik), new { id });
            }

            ModelState.AddModelError(nameof(form.BaslangicSaati),
                "Bu saat aralığı, hekimin aynı gündeki başka bir aralığıyla çakışıyor.");
        }
        catch (PostgresException hata)
            when (hata.SqlState == PostgresErrorCodes.SerializationFailure)
        {
            ModelState.AddModelError(string.Empty,
                "Program aynı anda güncellendi. Kaydetmeyi tekrar dene.");
        }
        catch (DbUpdateException hata)
            when (hata.InnerException is PostgresException postgresHatasi &&
                  postgresHatasi.SqlState == PostgresErrorCodes.SerializationFailure)
        {
            ModelState.AddModelError(string.Empty,
                "Program aynı anda güncellendi. Kaydetmeyi tekrar dene.");
        }

        return await MusaitlikFormunuGoster(id, form);
    }

    private async Task<IActionResult> MusaitlikFormunuGoster(
        int id, VeterinerMusaitlikFormu form)
    {
        var hekim = await _context.VeterinerHekimler.FindAsync(id);

        if (hekim is null)
        {
            return NotFound();
        }

        form.HekimId = hekim.Id;
        form.HekimAdi = hekim.AdSoyad;
        form.KlinikSaatleri = await _context.KlinikCalismaSaatleri.AsNoTracking()
            .ToDictionaryAsync(k => k.Gun);
        form.Araliklar = await _context.VeterinerMusaitlikleri
            .AsNoTracking()
            .Where(aralik => aralik.VeterinerHekimId == id)
            .OrderBy(aralik => (int)aralik.Gun == 0 ? 7 : (int)aralik.Gun)
            .ThenBy(aralik => aralik.BaslangicSaati)
            .ToListAsync();

        return View("Musaitlik", form);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MusaitlikSil(
    [FromRoute] int id,
    [FromForm] int aralikId)
    {
        var silinenKayitSayisi = await _context.VeterinerMusaitlikleri
            .Where(aralik => aralik.VeterinerHekimId == id &&
                             aralik.Id == aralikId)
            .ExecuteDeleteAsync();

        if (silinenKayitSayisi == 0)
        {
            return NotFound();
        }

        TempData["BasariMesaji"] = "Müsaitlik aralığı kaldırıldı.";
        return RedirectToAction(nameof(Musaitlik), new { id });
    }
}
