using System.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services;

public class RandevuServisi
{
    private readonly KlinikDbContext _context;

    private static readonly TimeZoneInfo KlinikSaatDilimi =
        TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public RandevuServisi(KlinikDbContext context)
    {
        _context = context;
    }

    public async Task<(int? RandevuId, string? Hata)> OlusturAsync(
        string sahipId,
        int hayvanId,
        int hekimId,
        int hizmetId,
        DateOnly tarih,
        TimeOnly saat)
    {
        var yerelBaslangic = tarih.ToDateTime(saat);
        var baslangicUtc = TimeZoneInfo.ConvertTimeToUtc(
            yerelBaslangic, KlinikSaatDilimi);

        if (baslangicUtc <= DateTime.UtcNow)
        {
            return (null, "Gelecekte bir randevu saati seç.");
        }

        try
        {
            await using var islem = await _context.Database
                .BeginTransactionAsync(IsolationLevel.Serializable);

            var hayvanSahibineAit = await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == hayvanId && h.SahipId == sahipId);

            if (!hayvanSahibineAit)
            {
                return (null, "Seçilen hayvan hesabında bulunamadı.");
            }

            var hizmet = await _context.VeterinerHizmetleri
                .Where(v => v.VeterinerHekimId == hekimId &&
                            v.HizmetId == hizmetId)
                .Select(v => new { v.Hizmet.SureDakika, v.Hizmet.Ucret })
                .SingleOrDefaultAsync();

            if (hizmet is null)
            {
                return (null, "Seçilen hekim bu hizmeti vermiyor.");
            }

            var bitisZamani = saat.ToTimeSpan()
                + TimeSpan.FromMinutes(hizmet.SureDakika);

            if (hizmet.SureDakika <= 0 || bitisZamani >= TimeSpan.FromDays(1))
            {
                return (null, "Hizmet süresi aynı gün içinde tamamlanmalı.");
            }

            var bitisSaati = TimeOnly.FromTimeSpan(bitisZamani);
            var gun = tarih.DayOfWeek;

            var musait = await _context.VeterinerMusaitlikleri.AnyAsync(m =>
                m.VeterinerHekimId == hekimId &&
                m.Gun == gun &&
                m.BaslangicSaati <= saat &&
                m.BitisSaati >= bitisSaati);

            if (!musait)
            {
                return (null, "Hizmetin tamamı hekimin müsaitlik aralığına sığmıyor.");
            }

            var bitisUtc = baslangicUtc.AddMinutes(hizmet.SureDakika);

            var cakismaVar = await _context.Randevular.AnyAsync(r =>
                (r.VeterinerHekimId == hekimId || r.EvcilHayvanId == hayvanId) &&
                (r.Durum == RandevuDurumu.Bekliyor ||
                 r.Durum == RandevuDurumu.Onaylandi) &&
                r.BaslangicUtc < bitisUtc &&
                baslangicUtc < r.BitisUtc);

            if (cakismaVar)
            {
                return (null, "Bu saatlerde hekimin veya hayvanın başka bir randevusu var.");
            }

            var randevu = new Randevu
            {
                EvcilHayvanId = hayvanId,
                VeterinerHekimId = hekimId,
                HizmetId = hizmetId,
                BaslangicUtc = baslangicUtc,
                BitisUtc = bitisUtc,
                SureDakika = hizmet.SureDakika,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _context.Randevular.Add(randevu);
            await _context.SaveChangesAsync();
            await islem.CommitAsync();

            return (randevu.Id, null);
        }
        catch (Exception hata) when (
            hata.GetBaseException() is PostgresException
            { SqlState: PostgresErrorCodes.SerializationFailure })
        {
            return (null, "Randevu bilgileri aynı anda değişti. Saatleri yenileyip tekrar dene.");
        }
    }
    public async Task<List<UygunRandevuSaati>> UygunSaatleriGetirAsync(
    string sahipId, int hayvanId, int hizmetId, DateOnly tarih)
    {
        var sonuc = new List<UygunRandevuSaati>();

        var hayvanSahibineAit = await _context.EvcilHayvanlar
            .AnyAsync(h => h.Id == hayvanId && h.SahipId == sahipId);

        if (!hayvanSahibineAit)
        {
            return sonuc;
        }

        var sureDakika = await _context.Hizmetler
            .Where(h => h.Id == hizmetId)
            .Select(h => (int?)h.SureDakika)
            .SingleOrDefaultAsync();

        if (sureDakika is null || sureDakika <= 0 || sureDakika >= 24 * 60)
        {
            return sonuc;
        }

        var simdiUtc = DateTime.UtcNow;
        var bugun = DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(simdiUtc, KlinikSaatDilimi));

        if (tarih < bugun || tarih == DateOnly.MaxValue)
        {
            return sonuc;
        }

        var gun = tarih.DayOfWeek;

        var araliklar = await _context.VeterinerMusaitlikleri
            .Where(m => m.Gun == gun &&
                _context.VeterinerHizmetleri.Any(v =>
                    v.VeterinerHekimId == m.VeterinerHekimId &&
                    v.HizmetId == hizmetId))
            .OrderBy(m => m.VeterinerHekim.AdSoyad)
            .ThenBy(m => m.VeterinerHekimId)
            .ThenBy(m => m.BaslangicSaati)
            .Select(m => new
            {
                HekimId = m.VeterinerHekimId,
                HekimAdi = m.VeterinerHekim.AdSoyad,
                m.BaslangicSaati,
                m.BitisSaati
            })
            .ToListAsync();

        var gunBaslangiciUtc = TimeZoneInfo.ConvertTimeToUtc(
            tarih.ToDateTime(TimeOnly.MinValue), KlinikSaatDilimi);

        var gunSonuUtc = TimeZoneInfo.ConvertTimeToUtc(
            tarih.AddDays(1).ToDateTime(TimeOnly.MinValue), KlinikSaatDilimi);

        var hekimIdleri = araliklar.Select(a => a.HekimId).Distinct().ToList();

        var doluRandevular = await _context.Randevular
            .Where(r =>
                (hekimIdleri.Contains(r.VeterinerHekimId) || r.EvcilHayvanId == hayvanId) &&
                (r.Durum == RandevuDurumu.Bekliyor || r.Durum == RandevuDurumu.Onaylandi) &&
                r.BaslangicUtc < gunSonuUtc &&
                gunBaslangiciUtc < r.BitisUtc)
            .Select(r => new
            {
                r.VeterinerHekimId,
                r.EvcilHayvanId,
                r.BaslangicUtc,
                r.BitisUtc
            })
            .ToListAsync();

        var hizmetSuresi = TimeSpan.FromMinutes(sureDakika.Value);
        var secimAraligi = TimeSpan.FromMinutes(15);

        foreach (var aralik in araliklar)
        {
            var sonSaat = aralik.BitisSaati.ToTimeSpan();

            for (var saat = aralik.BaslangicSaati.ToTimeSpan();
                 saat + hizmetSuresi <= sonSaat;
                 saat += secimAraligi)
            {
                var baslangic = TimeOnly.FromTimeSpan(saat);
                var baslangicUtc = TimeZoneInfo.ConvertTimeToUtc(
                    tarih.ToDateTime(baslangic), KlinikSaatDilimi);
                var bitisUtc = baslangicUtc.Add(hizmetSuresi);

                var dolu = doluRandevular.Any(r =>
                    (r.VeterinerHekimId == aralik.HekimId || r.EvcilHayvanId == hayvanId) &&
                    r.BaslangicUtc < bitisUtc &&
                    baslangicUtc < r.BitisUtc);

                if (baslangicUtc > simdiUtc && !dolu)
                {
                    sonuc.Add(new UygunRandevuSaati
                    {
                        HekimId = aralik.HekimId,
                        HekimAdi = aralik.HekimAdi,
                        Baslangic = baslangic,
                        Bitis = TimeOnly.FromTimeSpan(saat + hizmetSuresi)
                    });
                }
            }
        }

        return sonuc;
    }
}