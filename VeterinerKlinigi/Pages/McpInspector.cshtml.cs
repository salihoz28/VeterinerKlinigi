using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace VeterinerKlinigi.Mcp;

public static class InspectorAyarlari
{
    internal const string Sema = "Klinik.McpInspector";
    internal const int Dakika = 10;

    // Program.cs içinde Identity kaydından sonra ve builder.Build() öncesinde çağrılır.
    public static void AddMcpInspector(this WebApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            return;
        }

        builder.Services.AddAuthentication().AddBearerToken(Sema, ayarlar =>
        {
            ayarlar.BearerTokenExpiration = TimeSpan.FromMinutes(Dakika);
        });

        builder.Services.ConfigureApplicationCookie(cerez =>
        {
            // /McpTest ve normal site istekleri mevcut Identity oturumunu kullanır.
            // Yerel /mcp isteğinde Bearer başlığı varsa doğrulamayı ASP.NET Core yapar.
            var giriseYonlendir = cerez.Events.OnRedirectToLogin;
            cerez.Events.OnRedirectToLogin = durum =>
            {
                if (YerelHttps(durum.HttpContext) && durum.Request.Path.StartsWithSegments("/mcp"))
                {
                    durum.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    durum.Response.Headers["WWW-Authenticate"] = "Bearer";
                    return Task.CompletedTask;
                }
                return giriseYonlendir(durum);
            };

            var oncekiSecim = cerez.ForwardDefaultSelector;
            cerez.ForwardDefaultSelector = baglam =>
            {
                var istek = baglam.Request;
                if (YerelHttps(baglam) && istek.Path.StartsWithSegments("/mcp") &&
                    istek.Headers.Authorization.ToString().StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                {
                    return Sema;
                }

                return oncekiSecim?.Invoke(baglam);
            };
        });
    }

    internal static bool YerelHttps(HttpContext baglam)
    {
        var ip = baglam.Connection.RemoteIpAddress;
        return baglam.Request.IsHttps &&
               string.Equals(baglam.Request.Host.Host, "localhost", StringComparison.OrdinalIgnoreCase) &&
               ip is not null && IPAddress.IsLoopback(ip);
    }
}

[Authorize(Roles = "Üye")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class McpInspectorModel : PageModel
{
    public string? BaslikDegeri { get; private set; }
    public string? Uyari { get; private set; }

    // Razor Pages POST isteklerinde sahtecilik önleme belirtecini doğrular.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!Kullanilabilir()) return NotFound();

        var semalar = HttpContext.RequestServices.GetRequiredService<IAuthenticationSchemeProvider>();
        var sema = InspectorAyarlari.Sema;
        if (await semalar.GetSchemeAsync(sema) is null)
        {
            Uyari = "Program.cs içinde builder.Build() satırından önce builder.AddMcpInspector(); çağrısını ekle.";
            return Page();
        }

        // Kimlik sadece oturumdan gelir. Formdan kullanıcı veya rol kabul edilmez.
        var yonetici = HttpContext.RequestServices.GetRequiredService<UserManager<IdentityUser>>();
        var uye = await yonetici.GetUserAsync(User);
        if (uye is null || !await yonetici.IsInRoleAsync(uye, "Üye") ||
            (yonetici.SupportsUserLockout && await yonetici.IsLockedOutAsync(uye)))
        {
            return Forbid();
        }

        // Yalnızca üye kimliği ile üye rolünü aktar. Ek roller ve yenileme anahtarı verilmez.
        var kimlik = new ClaimsIdentity(sema);
        kimlik.AddClaim(new Claim(ClaimTypes.NameIdentifier, uye.Id));
        kimlik.AddClaim(new Claim(ClaimTypes.Role, "Üye"));

        var ayarlar = HttpContext.RequestServices
            .GetRequiredService<IOptionsMonitor<BearerTokenOptions>>().Get(sema);
        var simdi = DateTimeOffset.UtcNow;
        var ozellikler = new AuthenticationProperties
        {
            IssuedUtc = simdi,
            ExpiresUtc = simdi.Add(ayarlar.BearerTokenExpiration),
            AllowRefresh = false
        };
        var bilet = new AuthenticationTicket(new ClaimsPrincipal(kimlik), ozellikler, sema + ":AccessToken");
        BaslikDegeri = "Bearer " + ayarlar.BearerTokenProtector.Protect(bilet);
        return Page();
    }

    public IActionResult OnGet()
    {
        if (!Kullanilabilir()) return NotFound();
        return Page();
    }

    private bool Kullanilabilir()
    {
        var ortam = HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
        return ortam.IsDevelopment() && InspectorAyarlari.YerelHttps(HttpContext);
    }
}
