using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Dtos;

namespace VeterinerKlinigi.Services;

public class AsiTakvimiServisi
{
    private readonly KlinikDbContext _context;

    public AsiTakvimiServisi(KlinikDbContext context)
    {
        _context = context;
    }

    public async Task<(string HayvanAdi, List<AsiTakvimiDto> Kayitlar)?> GetirAsync(
        string sahipId, int hayvanId, bool sadeceYaklasan = false)
    {
        var hayvanAdi = await _context.EvcilHayvanlar
            .Where(h => h.Id == hayvanId && h.SahipId == sahipId)
            .Select(h => h.Ad)
            .SingleOrDefaultAsync();

        if (hayvanAdi is null)
        {
            return null;
        }

        var sorgu = _context.AsiKayitlari
            .Where(a => a.EvcilHayvanId == hayvanId &&
                        a.EvcilHayvan.SahipId == sahipId);

        if (sadeceYaklasan)
        {
            var saatDilimi = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
            var bugun = DateOnly.FromDateTime(
                TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, saatDilimi));

            sorgu = sorgu
                .Where(a => a.SonrakiDozTarihi.HasValue &&
                            a.SonrakiDozTarihi.Value >= bugun)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ThenBy(a => a.Id);
        }
        else
        {
            sorgu = sorgu
                .OrderByDescending(a => a.UygulamaTarihi)
                .ThenByDescending(a => a.Id);
        }

        var kayitlar = await sorgu
            .Select(a => new AsiTakvimiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                UygulamaTarihi = a.UygulamaTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            })
            .ToListAsync();

        return (hayvanAdi, kayitlar);
    }
}