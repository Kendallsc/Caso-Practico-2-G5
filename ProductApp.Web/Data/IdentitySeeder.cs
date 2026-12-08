using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProductApp.Web.Security;

namespace ProductApp.Web.Data;

/// <summary>
/// Datos iniciales de seguridad: roles Administrator, Manager y User, y un usuario demo de cada uno.
/// Se ejecuta al arrancar la app (ver Program.cs).
/// </summary>
public static class IdentitySeeder
{
    // Usuarios para la demo (correo, contraseña, rol)
    private static readonly (string Email, string Password, string Role)[] DemoUsers =
    {
        ("admin@productdb.com", "Admin123!", AppRoles.Administrator),
        ("manager@productdb.com", "Manager123!", AppRoles.Manager),
        ("user@productdb.com", "User123!", AppRoles.User)
    };

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // Si todavía no se ha creado la migración de Identity, no se puede sembrar nada.
        if (!db.Database.GetMigrations().Any())
        {
            logger.LogWarning("No hay migraciones de Identity. Ejecute: Add-Migration InitialIdentity -Context ApplicationDbContext");
            return;
        }

        await db.Database.MigrateAsync(); // crea/actualiza las tablas [Identity].*

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { AppRoles.Administrator, AppRoles.Manager, AppRoles.User })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var (email, password, role) in DemoUsers)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user is null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    logger.LogError("No se pudo crear {Email}: {Errors}", email, string.Join(", ", result.Errors.Select(e => e.Description)));
                    continue;
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);
        }
    }
}
