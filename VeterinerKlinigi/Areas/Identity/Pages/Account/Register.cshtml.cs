using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly KlinikDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public RegisterModel(
        KlinikDbContext context,
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager)
    {
        _context = context;
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public KayitFormu Input { get; set; } = new();

    public class KayitFormu
    {
        [Required(ErrorMessage = "E-posta adresini gir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi gir.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parolanı gir.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Parolanı tekrar gir.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Parolalar eşleşmiyor.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var eposta = Input.Email.Trim();
        var kullanici = new IdentityUser
        {
            UserName = eposta,
            Email = eposta
        };

        await using var islem = await _context.Database.BeginTransactionAsync();

        var kayitSonucu = await _userManager.CreateAsync(kullanici, Input.Password);

        if (!kayitSonucu.Succeeded)
        {
            foreach (var hata in kayitSonucu.Errors)
            {
                ModelState.AddModelError(string.Empty, hata.Description);
            }

            return Page();
        }

        var rolSonucu = await _userManager.AddToRoleAsync(kullanici, "Üye");

        if (!rolSonucu.Succeeded)
        {
            ModelState.AddModelError(string.Empty, "Üye rolü atanamadı.");
            return Page();
        }

        await islem.CommitAsync();
        await _signInManager.SignInAsync(kullanici, isPersistent: false);

        return LocalRedirect(Url.Content("~/"));
    }
}