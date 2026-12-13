using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers;

[Authorize]
[AutoValidateAntiforgeryToken]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public class HesabimController : Controller
{
    private const string AdTipi = "klinik:gorunen_ad";
    private readonly KlinikDbContext _context;
    private readonly UserManager<IdentityUser> _users;
    private readonly SignInManager<IdentityUser> _signIn;
    private readonly string? _adminEposta;

    public HesabimController(KlinikDbContext context, UserManager<IdentityUser> users,
        SignInManager<IdentityUser> signIn, IConfiguration ayarlar)
    {
        _context = context;
        _users = users;
        _signIn = signIn;
        _adminEposta = ayarlar["AdminAyarlari:Eposta"]?.Trim();
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? sekme)
    {
        var uye = await _users.GetUserAsync(User);
        if (uye is null) return Challenge();

        return await Goster(uye, sekme);
    }

    [HttpPost]
    public async Task<IActionResult> ProfilKaydet([FromForm(Name = "Profil")] HesapProfilFormu form)
    {
        var uye = await _users.GetUserAsync(User);
        if (uye is null) return Challenge();
        if (!await Dogrula(uye, form.MevcutParola))
            return await Goster(uye, "profil", form);

        var yeniAd = form.GorunenAd?.Trim() ?? "";
        var telefon = string.IsNullOrWhiteSpace(form.Telefon) ? null :
            new string(form.Telefon.Where(c => char.IsAsciiDigit(c) || c == '+').ToArray());
        var eskiAd = (await _users.GetClaimsAsync(uye)).FirstOrDefault(c => c.Type == AdTipi);

        // Telefon ve kişisel ad birlikte kaydedilir. Klinik hekim kaydı değişmez.
        await using var islem = await _context.Database.BeginTransactionAsync();
        IdentityResult sonuc = IdentityResult.Success;
        if (telefon != uye.PhoneNumber)
            sonuc = await _users.SetPhoneNumberAsync(uye, telefon);

        if (sonuc.Succeeded && (eskiAd?.Value ?? "") != yeniAd)
        {
            var ad = new Claim(AdTipi, yeniAd);
            if (eskiAd is null)
                sonuc = await _users.AddClaimAsync(uye, ad);
            else if (yeniAd.Length == 0)
                sonuc = await _users.RemoveClaimAsync(uye, eskiAd);
            else
                sonuc = await _users.ReplaceClaimAsync(uye, eskiAd, ad);
        }

        if (!sonuc.Succeeded)
        {
            await islem.RollbackAsync();
            return Hata("profil", "Bilgiler kaydedilemedi. Sayfayı yenileyip tekrar dene.");
        }

        await islem.CommitAsync();
        return await Basarili(uye, "profil", "Profil bilgilerin kaydedildi.");
    }

    [HttpPost]
    public async Task<IActionResult> EpostaDegistir([FromForm(Name = "Eposta")] HesapEpostaFormu form)
    {
        var uye = await _users.GetUserAsync(User);
        if (uye is null) return Challenge();
        if (EpostaKilidi(uye) is not null) return Forbid();

        if (!await Dogrula(uye, form.MevcutParola))
            return await Goster(uye, "eposta", eposta: form);

        var adres = form.YeniEposta.Trim();
        var normal = _users.NormalizeEmail(adres);
        var kullaniciAdi = _users.NormalizeName(adres);

        if (normal == _users.NormalizeEmail(uye.Email))
        {
            ModelState.AddModelError("Eposta.YeniEposta", "Bu adresi zaten kullanıyorsun.");
        }
        else if (AdminAdresi(adres) || await _context.Users.AnyAsync(k =>
            k.Id != uye.Id && (k.NormalizedEmail == normal || k.NormalizedUserName == kullaniciAdi)))
        {
            ModelState.AddModelError("Eposta.YeniEposta", "Bu e-posta adresi kullanılamıyor.");
        }

        if (!ModelState.IsValid) return await Goster(uye, "eposta", eposta: form);
        try
        {
            // Register sayfasındaki gibi kullanıcı adı ve e-posta aynıdır.
            // SetEmailAsync her iki alanı da tek güncellemede doğrular ve normalleştirir.
            uye.UserName = adres;
            var sonuc = await _users.SetEmailAsync(uye, adres);
            if (!sonuc.Succeeded)
            {
                if (sonuc.Errors.Any(h => h.Code == "ConcurrencyFailure"))
                    return Hata("eposta", "Hesap bilgileri değişti. Yenileyip tekrar dene.");
                return Hata("eposta", "Bu adres kullanılamıyor. Yazımını kontrol et veya farklı bir adres dene.");
            }
        }
        catch (DbUpdateException hata) when (hata.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            return Hata("eposta", "Bu e-posta adresi kullanılamıyor.");
        }

        return await Basarili(uye, "eposta", "E-postan değiştirildi. Bir sonraki girişinde yeni adresini kullan.");
    }

    [HttpPost]
    public async Task<IActionResult> ParolaDegistir([FromForm(Name = "Parola")] HesapParolaFormu form)
    {
        var uye = await _users.GetUserAsync(User);
        if (uye is null) return Challenge();

        if (ModelState.IsValid && form.MevcutParola == form.YeniParola)
            ModelState.AddModelError("Parola.YeniParola", "Mevcut parolandan farklı bir parola seç.");

        if (!await Dogrula(uye, form.MevcutParola))
            return await Goster(uye, "parola");

        var sonuc = await _users.ChangePasswordAsync(uye, form.MevcutParola, form.YeniParola);
        if (!sonuc.Succeeded)
        {
            foreach (var hata in sonuc.Errors)
            {
                var mesaj = hata.Code switch
                {
                    "PasswordTooShort" => $"Parola en az {_users.Options.Password.RequiredLength} karakter olmalı.",
                    "PasswordRequiresDigit" => "En az bir rakam kullan.",
                    "PasswordRequiresUpper" => "En az bir büyük harf kullan (A-Z).",
                    "PasswordRequiresLower" => "En az bir küçük harf kullan (a-z).",
                    "PasswordRequiresNonAlphanumeric" => "En az bir özel karakter kullan.",
                    "PasswordRequiresUniqueChars" => "Daha fazla farklı karakter kullan.",
                    "PasswordMismatch" => "Mevcut parola hatalı.",
                    _ => "Parola değiştirilemedi. Sayfayı yenileyip tekrar dene."
                };
                ModelState.AddModelError("", mesaj);
            }
            return await Goster(uye, "parola");
        }

        return await Basarili(uye, "parola", "Parolan değiştirildi.");
    }

    private async Task<bool> Dogrula(IdentityUser uye, string parola)
    {
        if (!ModelState.IsValid) return false;
        var sonuc = await _signIn.CheckPasswordSignInAsync(uye, parola, lockoutOnFailure: true);
        if (sonuc.Succeeded) return true;
        ModelState.AddModelError("", sonuc.IsLockedOut
            ? "Çok sayıda başarısız deneme yapıldı. Lütfen daha sonra tekrar dene."
            : "Mevcut parola doğrulanamadı.");
        return false;
    }

    private bool AdminAdresi(string? eposta)
    {
        return !string.IsNullOrWhiteSpace(_adminEposta) &&
               _users.NormalizeEmail(eposta) == _users.NormalizeEmail(_adminEposta);
    }

    private string? EpostaKilidi(IdentityUser uye)
    {
        if (AdminAdresi(uye.Email) || AdminAdresi(uye.UserName))
            return "Uygulama açılırken ana yönetici bu adresle bulunuyor. Bu adresi buradan değiştiremezsin.";
        var ayar = _users.Options.SignIn;
        if (ayar.RequireConfirmedAccount || ayar.RequireConfirmedEmail)
            return "Adres değişikliği için e-posta doğrulaması gerekiyor.";
        return null;
    }

    private async Task<IActionResult> Goster(IdentityUser uye, string? sekme,
        HesapProfilFormu? profil = null, HesapEpostaFormu? eposta = null)
    {
        var ad = (await _users.GetClaimsAsync(uye)).FirstOrDefault(c => c.Type == AdTipi)?.Value;
        var model = new HesabimSayfasi
        {
            Sekme = sekme == "eposta" || sekme == "parola" ? sekme : "profil",
            Baslik = ad ?? uye.Email ?? uye.UserName ?? "Hesabım",
            EpostaAdresi = uye.Email ?? "",
            EpostaKilidi = EpostaKilidi(uye),
            Roller = await _users.GetRolesAsync(uye),
            Profil = profil ?? new HesapProfilFormu { GorunenAd = ad, Telefon = uye.PhoneNumber },
            Eposta = eposta ?? new HesapEpostaFormu(),
            ParolaKurali = ParolaKurali()
        };
        return View("Index", model);
    }

    private string ParolaKurali()
    {
        var ayar = _users.Options.Password;
        var kurallar = new List<string> { $"en az {ayar.RequiredLength} karakter" };
        if (ayar.RequireUppercase) kurallar.Add("büyük harf (A-Z)");
        if (ayar.RequireLowercase) kurallar.Add("küçük harf (a-z)");
        if (ayar.RequireDigit) kurallar.Add("rakam");
        if (ayar.RequireNonAlphanumeric) kurallar.Add("özel karakter");
        if (ayar.RequiredUniqueChars > 1) kurallar.Add($"en az {ayar.RequiredUniqueChars} farklı karakter");
        return "Parola koşulları — " + string.Join(", ", kurallar) + ".";
    }

    private IActionResult Hata(string sekme, string mesaj)
    {
        TempData["HesapHata"] = mesaj;
        return RedirectToAction(nameof(Index), new { sekme });
    }

    private async Task<IActionResult> Basarili(IdentityUser uye, string sekme, string mesaj)
    {
        await _signIn.RefreshSignInAsync(uye);
        TempData["HesapBasari"] = mesaj;
        return RedirectToAction(nameof(Index), new { sekme });
    }
}
