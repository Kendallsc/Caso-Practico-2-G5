using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProductApp.Repository.Data;
using ProductApp.Repository.Repositories;

namespace ProductApp.Repository;

/// <summary>
/// Registra el DbContext de ProductDB y los repositorios en el contenedor de dependencias.
/// Se llama desde Program.cs con builder.Services.AddRepositoryLayer(connectionString).
/// </summary>
public static class RepositoryServiceCollectionExtensions
{
    public static IServiceCollection AddRepositoryLayer(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProductDbContext>(options => options.UseSqlServer(connectionString));

        // Registro genérico abierto: IRepository<Category> → Repository<Category>, etc.
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Repositorio específico con Include() para productos
        services.AddScoped<IProductRepository, ProductRepository>();

        // ---- Caso Práctico 2 ----
        services.AddScoped<ITaskRepository, TaskRepository>(); // Persona 2: cola de tareas
        services.AddScoped<IUnitOfWork, UnitOfWork>();         // Persona 1: transacciones del Factory

        return services;
    }
}
