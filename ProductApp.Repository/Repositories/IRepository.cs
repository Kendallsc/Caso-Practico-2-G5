using System.Linq.Expressions;

namespace ProductApp.Repository.Repositories;

/// <summary>
/// Repositorio genérico: operaciones CRUD comunes para cualquier entidad.
/// Business depende de esta interfaz, nunca del DbContext directamente.
/// </summary>
/// <typeparam name="T">Entidad de EF Core (ej. Category, Product).</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>Todos los registros, sin tracking (solo lectura).</summary>
    Task<List<T>> GetAllAsync();

    /// <summary>Un registro por su llave primaria (con tracking, para poder modificarlo).</summary>
    Task<T?> GetByIdAsync(object id);

    /// <summary>¿Existe algún registro que cumpla la condición? (útil para validar duplicados).</summary>
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

    /// <summary>Primer registro que cumpla la condición, o null (lo usa el Factory para "buscar o crear").</summary>
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);

    void Delete(T entity);

    /// <summary>Guarda los cambios pendientes (SaveChanges). Lanza RepositoryException si la BD rechaza la operación.</summary>
    Task SaveAsync();
}
