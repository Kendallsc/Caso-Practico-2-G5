using Microsoft.Extensions.DependencyInjection;
using ProductApp.Business.Factories;
using ProductApp.Business.Interfaces;
using ProductApp.Business.Services;

namespace ProductApp.Business;

/// <summary>
/// Registra todos los servicios de negocio en el contenedor de inyección de dependencias.
/// Se llama desde Program.cs con builder.Services.AddBusinessLayer().
/// </summary>
public static class BusinessServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IComponentService, ComponentService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IUserService, UserService>();

        // ---- Caso Práctico 2 ----
        services.AddScoped<IProductFactory, ProductFactory>();             // Persona 1
        services.AddScoped<ITaskExecutionService, TaskExecutionService>(); // Persona 2
        services.AddScoped<IBackgroundTaskService, BackgroundTaskService>(); // Persona 3
        return services;
    }
}
