using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace labapp.Models.ef;

public static class DbSeeder
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<AppDbContext>();
        var roles = services.GetRequiredService<RoleManager<IdentityRole>>();
        var users = services.GetRequiredService<UserManager<IdentityUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        await db.Database.MigrateAsync();

        if (!await roles.RoleExistsAsync("Admin"))
            await roles.CreateAsync(new IdentityRole("Admin"));

        var admin = await users.FindByEmailAsync("admin@bookstore.local");
        if (admin is null)
        {
            admin = new IdentityUser
            {
                UserName = "admin@bookstore.local",
                Email = "admin@bookstore.local",
                EmailConfirmed = true
            };
            await users.CreateAsync(admin, config["Seed:AdminPassword"]!);
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
            await users.AddToRoleAsync(admin, "Admin");

        var claims = await users.GetClaimsAsync(admin);
        if (!claims.Any(c => c.Type == "permission" && c.Value == "books.delete"))
            await users.AddClaimAsync(admin, new Claim("permission", "books.delete"));
    }
}