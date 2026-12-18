using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize(Roles = "Üye")]
public class SaglikKarnesiController : Controller
{
    private readonly KlinikDbContext _db;
    private readonly UserManager<IdentityUser> _uyeler;

    public SaglikKarnesiController(KlinikDbContext db, UserManager<IdentityUser> uyeler)
    {
        _db = db;
        _uyeler = uyeler;
    }

    [HttpGet]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> Index([FromRoute] int id, CancellationToken iptal)
    {
        var sahipId = _uyeler.GetUserId(User);
        if (sahipId is null)
            return Forbid();

        // Üye yalnızca kendi hayvanının karnesini açabilir.
        var hayvan = await _db.EvcilHayvanlar.AsNoTracking()
            .SingleOrDefaultAsync(h => h.Id == id && h.SahipId == sahipId, iptal);
        if (hayvan is null)
            return NotFound();

        var asilar = await _db.AsiKayitlari.AsNoTracking()
            .Where(a => a.EvcilHayvanId == id && a.EvcilHayvan.SahipId == sahipId)
            .OrderByDescending(a => a.UygulamaTarihi).ThenByDescending(a => a.Id)
            .ToListAsync(iptal);

        var muayeneler = await _db.Randevular.AsNoTracking()
            .Where(r => r.EvcilHayvanId == id && r.EvcilHayvan.SahipId == sahipId
                && r.Durum == RandevuDurumu.Tamamlandi)
            .OrderByDescending(r => r.BaslangicUtc).ThenByDescending(r => r.Id)
            .Select(r => new KarneMuayenesi(r.BaslangicUtc, r.Hizmet.Ad,
                r.VeterinerHekim.AdSoyad, r.MuayeneNotu))
            .ToListAsync(iptal);

        return View(new SaglikKarnesi(hayvan, asilar, muayeneler));
    }
}
