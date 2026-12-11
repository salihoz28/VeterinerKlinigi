using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;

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
}