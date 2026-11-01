using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Store.Domain.Constans;
using Store.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Infrastructure.Seeding;

public class IdentitySeeder(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager,
    IConfiguration configuration ) : IDataSeeder
{
    public int Order => 0;

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedRoleAsync(ct);
        await SeedSuperAdmin(ct);
    }

    private async Task SeedRoleAsync(CancellationToken ct = default)
    {
        if (await roleManager.Roles.AnyAsync(ct))
            return;
        foreach (var roleName in Roles.All)
        {
            await roleManager.CreateAsync(new ApplicationRole(roleName)
            {
                Description = $"{roleName} SystemRole"
            });
        }

    }
    private async Task SeedSuperAdmin(CancellationToken ct = default)
    {
        var section = configuration.GetSection("Seed:SuperAdmin");
        var email = section["Email"];
        var password = section["Password"];
        var displayName = section["DisplayName"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return;
        if (await userManager.Users.AnyAsync(u => u.Email == email))
            return;
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = displayName?? "Super Admin"

        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
            await userManager.AddToRoleAsync(user, Roles.SuperAdmin);
    }
}
