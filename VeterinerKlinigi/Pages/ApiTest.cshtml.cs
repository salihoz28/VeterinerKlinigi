using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Pages;

[Authorize(Roles = "Üye")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class ApiTestModel : PageModel
{
    private readonly KlinikDbContext _context;
    private readonly IWebHostEnvironment _ortam;

    public ApiTestModel(KlinikDbContext context, IWebHostEnvironment ortam)
    {
        _context = context;
        _ortam = ortam;
    }

    public record Secenek(int Id, string Ad);
    public List<Secenek> Hayvanlar { get; private set; } = new();
    public List<Secenek> Hizmetler { get; private set; } = new();
    public string Yarin { get; private set; } = "";

    public async Task<IActionResult> OnGetAsync()
    {
        if (!_ortam.IsDevelopment()) return NotFound();

        var sahipId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(sahipId)) return Forbid();

        // Bu iki sorgu yalnızca açılır listeleri doldurur.
        // Sonuç tablosu tarayıcının gönderdiği REST isteğinden gelir.
        Hayvanlar = await _context.EvcilHayvanlar.AsNoTracking()
            .Where(h => h.SahipId == sahipId)
            .OrderBy(h => h.Ad).ThenBy(h => h.Id)
            .Select(h => new Secenek(h.Id, h.Ad))
            .ToListAsync(HttpContext.RequestAborted);

        Hizmetler = await _context.Hizmetler.AsNoTracking()
            .OrderBy(h => h.Ad).ThenBy(h => h.Id)
            .Select(h => new Secenek(h.Id, h.Ad))
            .ToListAsync(HttpContext.RequestAborted);

        var saatDilimi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
        var bugun = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saatDilimi);
        Yarin = bugun.AddDays(1).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        return Page();
    }
}
