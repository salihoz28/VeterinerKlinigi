using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;
using Microsoft.AspNetCore.Http;
using ModelContextProtocol.Server;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class RandevuAraclari
{
    [McpServerTool(Name = "uygun_randevu_saatlerini_getir")]
    [Description("Üyenin seçtiği hayvan, hizmet ve tarih için uygun hekimleri ve randevu saatlerini listeler.")]
    public static async Task<string> UygunRandevuSaatleriniGetir(
        RandevuServisi servis,
        IHttpContextAccessor httpContextAccessor,
        [Description("Üyeye ait hayvanın ID değeri.")] int hayvanId,
        [Description("Seçilen klinik hizmetinin ID değeri.")] int hizmetId,
        [Description("Randevu tarihi, yyyy-MM-dd biçiminde.")] string tarih)
    {
        var sahipId = httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(sahipId))
        {
            return "Üye oturumu bulunamadı.";
        }

        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenTarih))
        {
            return "Tarihi yıl-ay-gün biçiminde girin. Örnek: 2026-12-15.";
        }

        var uygunSaatler = await servis.UygunSaatleriGetirAsync(
            sahipId, hayvanId, hizmetId, secilenTarih);

        return JsonSerializer.Serialize(uygunSaatler);
    }

    [McpServerTool(Name = "randevu_olustur", ReadOnly = false)]
    [Description("Üyenin kendi hayvanı için Bekliyor durumunda bir randevu kaydeder. " +
         "Önce uygun_randevu_saatlerini_getir aracından hekim ve saat seç, ardından kullanıcıdan onay al.")]
    public static async Task<string> RandevuOlustur(
         RandevuServisi servis,
         IHttpContextAccessor httpContextAccessor,
         [Description("Üyenin kendi hayvanının ID değeri.")] int hayvanId,
         [Description("Uygun saatler listesindeki HekimId.")] int hekimId,
         [Description("Sorgulanan hizmetin ID değeri.")] int hizmetId,
         [Description("Randevu günü (yyyy-MM-dd).")] string tarih,
         [Description("Türkiye saatiyle başlangıç saati (HH:mm).")] string saat)
    {
        var kullanici = httpContextAccessor.HttpContext?.User;
        var sahipId = kullanici?.FindFirstValue(ClaimTypes.NameIdentifier);

        if (kullanici?.Identity?.IsAuthenticated != true ||
            !kullanici.IsInRole("Üye") || string.IsNullOrWhiteSpace(sahipId))
        {
            throw new ModelContextProtocol.McpException("Bir üye hesabıyla giriş yap.");
        }

        if (hayvanId <= 0 || hekimId <= 0 || hizmetId <= 0)
        {
            throw new ModelContextProtocol.McpException("Hayvan, hekim ve hizmet numaralarını kontrol et.");
        }

        if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var secilenTarih))
        {
            throw new ModelContextProtocol.McpException("Tarihi yyyy-MM-dd biçiminde gir.");
        }

        // Uygun saatler listesindeki 10:30:00 ile elle girilen 10:30 aynı saattir.
        if (!TimeOnly.TryParseExact(saat, new[] { "HH:mm", "HH:mm:ss" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var secilenSaat) ||
            secilenSaat.Second != 0)
        {
            throw new ModelContextProtocol.McpException("Başlangıç saatini HH:mm biçiminde gir.");
        }

        var sonuc = await servis.OlusturAsync(
            sahipId, hayvanId, hekimId, hizmetId, secilenTarih, secilenSaat);

        if (sonuc.Hata is not null)
        {
            throw new ModelContextProtocol.McpException(sonuc.Hata);
        }

        return JsonSerializer.Serialize(new
        {
            randevuId = sonuc.RandevuId,
            durum = "Bekliyor",
            mesaj = "Randevu oluşturuldu."
        });
    }

}