using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using ProductApp.Business;
using ProductApp.Repository;
using ProductApp.Web.BackgroundServices;
using ProductApp.Web.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("ProductDBConnection")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión 'ProductDBConnection'.");

// ---------------------------------------------------------------- Seguridad (ASP.NET Core Identity)
// Las tablas de Identity se crean en la MISMA base ProductDB pero en el esquema [Identity],
// para no chocar con las tablas dbo.AspNet* viejas que trae el script.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString,
        sql => sql.MigrationsHistoryTable("__EFMigrationsHistory", ApplicationDbContext.Schema)));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false; // sin confirmación por correo (proyecto académico)
        options.Password.RequiredLength = 6;
        options.Lockout.MaxFailedAccessAttempts = 5;    // bloqueo tras 5 intentos fallidos
    })
    .AddRoles<IdentityRole>()                           // habilita [Authorize(Roles = "...")]
    .AddEntityFrameworkStores<ApplicationDbContext>();

// ---------------------------------------------------------------- Capas de la solución
builder.Services.AddRepositoryLayer(connectionString); // DbContext de ProductDB + repositorios
builder.Services.AddBusinessLayer();                   // servicios de negocio

// Caso Práctico 2: procesador de Background Tasks (corre cada 10 s mientras la app esté encendida)
builder.Services.AddHostedService<TaskProcessorService>();

// ---------------------------------------------------------------- MVC
builder.Services.AddControllersWithViews(options =>
{
    // Política global: TODO controlador requiere login, salvo los marcados con [AllowAnonymous]
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    options.Filters.Add(new AuthorizeFilter(policy));
});
builder.Services.AddRazorPages(); // páginas de Login/Register de Identity

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Cultura fija en-US: evita problemas al enviar decimales (2.99 vs 2,99) en los formularios
var culture = new CultureInfo("en-US");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ¿quién es? (cookie de Identity)
app.UseAuthorization();  // ¿tiene permiso?

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Aplica la migración de Identity (si existe) y crea roles + usuario admin
await IdentitySeeder.SeedAsync(app.Services);

app.Run();
