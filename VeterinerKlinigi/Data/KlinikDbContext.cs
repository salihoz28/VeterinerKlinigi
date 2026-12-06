using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data;

public class KlinikDbContext : IdentityDbContext<IdentityUser>
{
    public KlinikDbContext(DbContextOptions<KlinikDbContext> options)
        : base(options)
    {
    }

    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<VeterinerHekim> VeterinerHekimler => Set<VeterinerHekim>();
}