using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Admin")]
public class KlinikSaatleriController : Controller
{
    private readonly KlinikDbContext _context;
    private static readonly DayOfWeek[] Hafta =
    [
        DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
        DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
    ];

    public KlinikSaatleriController(KlinikDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var saatler = await _context.KlinikCalismaSaatleri.AsNoTracking()
            .ToDictionaryAsync(k => k.Gun);

        var form = new KlinikSaatleriFormu();
        foreach (var gun in Hafta)
        {
            saatler.TryGetValue(gun, out var kayit);
            form.Gunler.Add(new KlinikGunFormu
            {
                Gun = gun,
                Acik = kayit?.Acik ?? false,
                Acilis = kayit?.Acilis ?? new TimeOnly(9, 0),
                Kapanis = kayit?.Kapanis ?? new TimeOnly(18, 0)
            });
        }

        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(KlinikSaatleriFormu form)
    {
        if (form.Gunler.Count != Hafta.Length)
            return BadRequest("Haftanın yedi günü birlikte gönderilmeli.");

        for (var i = 0; i < Hafta.Length; i++)
        {
            var satir = form.Gunler[i];
            if (satir.Gun != Hafta[i])
                return BadRequest("Gün sırası geçersiz. Sayfayı yenile.");

            if (!satir.Acik) continue;

            if (satir.Acilis is null || satir.Kapanis is null)
                ModelState.AddModelError($"Gunler[{i}].Kapanis", "Açılış ve kapanış saatlerini gir.");
            else if (satir.Acilis >= satir.Kapanis)
                ModelState.AddModelError($"Gunler[{i}].Kapanis", "Kapanış açılıştan sonra olmalı.");
        }

        if (!ModelState.IsValid) return View(form);

        try
        {
            await using var islem = await _context.Database
                .BeginTransactionAsync(System.Data.IsolationLevel.Serializable);

            var saatler = await _context.KlinikCalismaSaatleri.ToDictionaryAsync(k => k.Gun);
            for (var i = 0; i < Hafta.Length; i++)
            {
                var gun = Hafta[i];
                var satir = form.Gunler[i];
                if (!saatler.TryGetValue(gun, out var kayit))
                {
                    kayit = new KlinikCalismaSaati
                    {
                        Gun = gun, Acilis = new TimeOnly(9, 0), Kapanis = new TimeOnly(18, 0)
                    };
                    _context.KlinikCalismaSaatleri.Add(kayit);
                }
                kayit.Acik = satir.Acik;
                if (satir.Acik)
                {
                    kayit.Acilis = satir.Acilis!.Value;
                    kayit.Kapanis = satir.Kapanis!.Value;
                }
            }

            await _context.SaveChangesAsync();
            await islem.CommitAsync();
        }
        catch (Exception hata) when (hata.GetBaseException() is PostgresException
               { SqlState: PostgresErrorCodes.SerializationFailure or PostgresErrorCodes.UniqueViolation })
        {
            ModelState.AddModelError("", "Saatler aynı anda değişti. Sayfayı yenileyip tekrar dene.");
            return View(form);
        }

        TempData["BasariMesaji"] = "Haftalık çalışma saatleri kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
