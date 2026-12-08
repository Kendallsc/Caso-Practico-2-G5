using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ProductApp.Web.Data;

/// <summary>
/// DbContext SOLO para la seguridad (ASP.NET Core Identity): usuarios, roles, claims, logins.
/// Es independiente de ProductDbContext (los datos del negocio).
/// Se maneja con migraciones (Code First); ProductDbContext se maneja con scaffolding (Database First).
/// </summary>
public class ApplicationDbContext : IdentityDbContext
{
    /// <summary>
    /// Esquema donde viven las tablas de Identity. ProductDB ya trae tablas dbo.AspNet* de un
    /// proyecto viejo (ASP.NET MVC 5) con otra estructura, así que se separan en [Identity].
    /// </summary>
    public const string Schema = "Identity";

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema(Schema);
    }
}
