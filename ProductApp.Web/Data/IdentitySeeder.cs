using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ProductApp.Web.Data;

/// <summary>
/// Datos iniciales de seguridad: roles "Admin" y "User" y un usuario administrador.
/// Se ejecuta al arrancar la app (ver Program.cs).
/// </summary>
public static class IdentitySeeder
{
    public const string AdminRole = "Admin";
    public const string UserRole = "User";

    // Credenciales del admin inicial (cámbielas si lo desea)
    private const string AdminEmail = "admin@productdb.com";
    private const string AdminPassword = "Admin123!";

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
        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await userManager.FindByEmailAsync(AdminEmail);
        if (admin is null)
        {
            admin = new IdentityUser { UserName = AdminEmail, Email = AdminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(admin, AdminPassword);
            if (!result.Succeeded)
            {
                logger.LogError("No se pudo crear el admin: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }
        }

        if (!await userManager.IsInRoleAsync(admin, AdminRole))
            await userManager.AddToRoleAsync(admin, AdminRole);
    }
}
