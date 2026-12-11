using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp;

[McpServerToolType]
public class AsiTakvimiAraclari
{
    [McpServerTool(Name = "asi_takvimini_getir")]
    [Description("Giriş yapan üyenin seçtiği hayvanın aşı takvimini getirir.")]
    public static async Task<string> AsiTakviminiGetir(
        AsiTakvimiServisi servis,
        IHttpContextAccessor httpContextAccessor,
        [Description("Üyenin seçtiği hayvanın ID değeri.")] int hayvanId,
        [Description("Yalnızca yaklaşan aşılar için true gönder.")] bool sadeceYaklasan = false)
    {
        var sahipId = httpContextAccessor.HttpContext?.User
            .FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(sahipId))
        {
            return "Üye oturumu bulunamadı.";
        }

        var sonuc = await servis.GetirAsync(sahipId, hayvanId, sadeceYaklasan);

        if (sonuc is null)
        {
            return "Hesabınıza ait böyle bir hayvan bulunamadı.";
        }

        var (hayvanAdi, kayitlar) = sonuc.Value;

        return JsonSerializer.Serialize(new { hayvanAdi, kayitlar });
    }
}