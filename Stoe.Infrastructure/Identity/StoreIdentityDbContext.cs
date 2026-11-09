using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities;
namespace Store.Infrastructure.Identity;

public class StoreIdentityDbContext(DbContextOptions<StoreIdentityDbContext> options) :
    IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(typeof(StoreIdentityDbContext).Assembly, type => type.Namespace == "Store.Infrastructure.Identity");
        base.OnModelCreating(builder);
    }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
}
