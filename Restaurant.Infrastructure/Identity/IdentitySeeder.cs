using Microsoft.AspNetCore.Identity;
using Restaurant.Application.Common;

namespace Restaurant.Infrastructure.Identity;

// Pri pokretanju pravi uloge i početnog admina, ako već ne postoje.
// Ne može kroz HasData, jer bi lozinka admina završila u migraciji, a time i u git-u.
public class IdentitySeeder
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public IdentitySeeder(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task SeedAsync(string adminEmail, string? adminPassword)
    {
        foreach (var role in new[] { Roles.Guest, Roles.Admin })
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                ThrowIfFailed(await _roleManager.CreateAsync(new IdentityRole(role)));
            }
        }

        if (await _userManager.FindByNameAsync(adminEmail) is not null)
        {
            return;
        }

        if (string.IsNullOrEmpty(adminPassword))
        {
            throw new InvalidOperationException("Nedostaje Admin:Password. Postavite ga kroz user-secrets.");
        }

        var admin = new IdentityUser { UserName = adminEmail, Email = adminEmail };
        ThrowIfFailed(await _userManager.CreateAsync(admin, adminPassword));
        ThrowIfFailed(await _userManager.AddToRoleAsync(admin, Roles.Admin));
    }

    private static void ThrowIfFailed(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                "Početni podaci nisu upisani: " + string.Join(" ", result.Errors.Select(e => e.Description)));
        }
    }
}
