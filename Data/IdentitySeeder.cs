using Microsoft.AspNetCore.Identity;
namespace SakilaApp.Data;

public static class IdentitySeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();

        string[] roles = { "Administrador", "Supervisor", "Operador", "Consulta" };

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var users = new List<(string Email, string Role, string Password)>
        {
            ("admin@espe.edu.ec", "Administrador", "Admin123*"),
            ("supervisor@espe.edu.ec", "Supervisor", "Admin123*"),
            ("operador@espe.edu.ec", "Operador", "Admin123*"),
            ("consulta@espe.edu.ec", "Consulta", "Admin123*")
        };

        foreach (var user in users)
        {
            var identityUser = await userManager.FindByEmailAsync(user.Email);
            if (identityUser == null)
            {
                identityUser = new IdentityUser
                {
                    UserName = user.Email,
                    Email = user.Email,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(identityUser, user.Password);
            }

            if (!await userManager.IsInRoleAsync(identityUser, user.Role))
            {
                await userManager.AddToRoleAsync(identityUser, user.Role);
            }
        }
    }
}