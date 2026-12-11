using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/randevular")]
[Authorize(Roles = "Üye")]
public class RandevularApiController : ControllerBase
{
    private readonly KlinikDbContext _context;
    private readonly RandevuServisi _randevuServisi;
    private readonly UserManager<IdentityUser> _userManager;

    public RandevularApiController(
        KlinikDbContext context,
        RandevuServisi randevuServisi,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _randevuServisi = randevuServisi;
        _userManager = userManager;
    }

    [HttpGet("uygun-saatler")]
    public async Task<ActionResult<List<UygunSaatDto>>> UygunSaatler(
        [FromQuery] int hayvanId,
        [FromQuery] int hizmetId,
        [FromQuery] DateOnly? tarih)
    {
        if (hayvanId <= 0 || hizmetId <= 0 || tarih is null)
        {
            return BadRequest(new
            {
                mesaj = "Hayvan, hizmet ve tarih bilgilerini gir."
            });
        }

        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var hayvanVar = await _context.EvcilHayvanlar.AnyAsync(h =>
            h.Id == hayvanId && h.SahipId == sahipId);

        if (!hayvanVar)
        {
            return NotFound(new { mesaj = "Hayvan bulunamadı." });
        }

        var hizmetVar = await _context.Hizmetler.AnyAsync(h => h.Id == hizmetId);

        if (!hizmetVar)
        {
            return NotFound(new { mesaj = "Hizmet bulunamadı." });
        }

        var saatler = await _randevuServisi.UygunSaatleriGetirAsync(
            sahipId, hayvanId, hizmetId, tarih.Value);

        var cevap = saatler.Select(saat => new UygunSaatDto
        {
            HekimId = saat.HekimId,
            HekimAdi = saat.HekimAdi,
            Baslangic = saat.Baslangic,
            Bitis = saat.Bitis
        }).ToList();

        return Ok(cevap);
    }
}