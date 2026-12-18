using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using Microsoft.AspNetCore.Identity;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.Mcp;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var baglantiDizesi = builder.Configuration.GetConnectionString("KlinikBaglantisi")
    ?? throw new InvalidOperationException("KlinikBaglantisi bulunamadı.");

builder.Services.AddDbContext<KlinikDbContext>(options =>
    options.UseNpgsql(baglantiDizesi));

builder.Services.AddRazorPages();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<KlinikDbContext>();

builder.Services.AddScoped<RandevuServisi>();
builder.Services.AddScoped<AsiTakvimiServisi>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddMcpServer()
    .WithHttpTransport()
    .WithTools<AsiTakvimiAraclari>()
    .WithTools<RandevuAraclari>();

builder.Services.AddHttpContextAccessor();
builder.AddMcpInspector();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var rolYoneticisi = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole>>();

    var kullaniciYoneticisi = scope.ServiceProvider
        .GetRequiredService<UserManager<IdentityUser>>();

    string[] roller = ["Admin", "Veteriner", "Üye"];

    foreach (var rol in roller)
    {
        if (!await rolYoneticisi.RoleExistsAsync(rol))
        {
            var sonuc = await rolYoneticisi.CreateAsync(new IdentityRole(rol));

            if (!sonuc.Succeeded)
            {
                throw new InvalidOperationException(
                    $"{rol} rolü oluşturulamadı.");
            }
        }
    }

    var adminEposta = app.Configuration["AdminAyarlari:Eposta"];

    if (!string.IsNullOrWhiteSpace(adminEposta))
    {
        var admin = await kullaniciYoneticisi.FindByEmailAsync(adminEposta)
            ?? throw new InvalidOperationException(
                "AdminAyarlari:Eposta adresine ait kayıtlı hesap bulunamadı.");

        if (!await kullaniciYoneticisi.IsInRoleAsync(admin, "Admin"))
        {
            var sonuc = await kullaniciYoneticisi.AddToRoleAsync(admin, "Admin");

            if (!sonuc.Succeeded)
            {
                throw new InvalidOperationException("Admin rolü atanamadı.");
            }
        }
    }
}
app.MapRazorPages();
app.MapMcp("/mcp")
    .RequireAuthorization();
app.Run();

