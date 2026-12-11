using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Dtos;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers;

[ApiController]
[Route("api/hayvanlar")]
[Authorize(Roles = "Üye")]
public class AsiTakvimiApiController : ControllerBase
{
    private readonly AsiTakvimiServisi _asiTakvimiServisi;
    private readonly UserManager<IdentityUser> _userManager;

    public AsiTakvimiApiController(
        AsiTakvimiServisi asiTakvimiServisi,
        UserManager<IdentityUser> userManager)
    {
        _asiTakvimiServisi = asiTakvimiServisi;
        _userManager = userManager;
    }

    [HttpGet("{hayvanId:int}/asi-takvimi")]
    public async Task<ActionResult<List<AsiTakvimiDto>>> Getir(
        [FromRoute] int hayvanId,
        [FromQuery] bool sadeceYaklasan = false)
    {
        if (hayvanId <= 0)
        {
            return BadRequest(new { mesaj = "Geçerli bir hayvan numarası gir." });
        }

        var sahipId = _userManager.GetUserId(User);

        if (sahipId is null)
        {
            return Forbid();
        }

        var sonuc = await _asiTakvimiServisi.GetirAsync(
            sahipId, hayvanId, sadeceYaklasan);

        if (sonuc is null)
        {
            return NotFound(new { mesaj = "Hayvan bulunamadı." });
        }

        return Ok(sonuc.Value.Kayitlar);
    }
}