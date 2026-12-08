using System.Linq.Expressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductApp.Repository.Data;

namespace ProductApp.Repository.Repositories;

/// <summary>
/// Implementación genérica del repositorio usando EF Core.
/// Los métodos son virtual para que un repositorio específico (ej. ProductRepository)
/// pueda sobrescribirlos, por ejemplo para incluir relaciones con Include().
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly ProductDbContext Context;
    protected readonly DbSet<T> DbSet;

    public Repository(ProductDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<List<T>> GetAllAsync()
        => await DbSet.AsNoTracking().ToListAsync();

    public virtual async Task<T?> GetByIdAsync(object id)
        => await DbSet.FindAsync(id);

    public virtual async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => await DbSet.AnyAsync(predicate);

    public virtual async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        => await DbSet.FirstOrDefaultAsync(predicate);

    public virtual async Task AddAsync(T entity)
        => await DbSet.AddAsync(entity);

    public virtual void Delete(T entity)
        => DbSet.Remove(entity);

    public async Task SaveAsync()
    {
        try
        {
            await Context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            // Se traduce el error técnico de SQL Server a un mensaje entendible.
            // Así Business no necesita conocer EF Core ni SqlClient.
            throw new RepositoryException(TranslateError(ex), ex);
        }
    }

    private static string TranslateError(DbUpdateException ex)
    {
        if (ex.InnerException is SqlException sql)
        {
            return sql.Number switch
            {
                547 => "No se puede completar la operación porque el registro está relacionado con otros datos (llave foránea).",
                2601 or 2627 => "Ya existe un registro con esos datos (valor duplicado).",
                8152 or 2628 => "Uno de los valores excede el tamaño permitido por la base de datos.",
                _ => $"Error de base de datos ({sql.Number}): {sql.Message}"
            };
        }
        return "Ocurrió un error al guardar los cambios en la base de datos.";
    }
}
