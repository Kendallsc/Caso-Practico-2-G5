using Microsoft.EntityFrameworkCore;
using ProductApp.Repository.Data;
using ProductApp.Repository.Entities;

namespace ProductApp.Repository.Repositories;

/// <summary>
/// Repositorio específico de la tabla Tasks (Background Tasks).
/// Tiene las consultas que el repositorio genérico no puede hacer: el orden FIFO
/// y el cambio de estado "atómico" para que una tarea no se ejecute dos veces.
/// </summary>
public interface ITaskRepository : IRepository<TaskItem>
{
    /// <summary>Todas las tareas, las más recientes primero (para la pantalla).</summary>
    Task<List<TaskItem>> GetAllOrderedAsync();

    /// <summary>La tarea más vieja con el estado indicado (FIFO: CreatedAt y luego Id).</summary>
    Task<TaskItem?> GetOldestByStatusAsync(string status);

    /// <summary>
    /// Cambia el estado SOLO si la tarea todavía tiene el estado esperado.
    /// Devuelve false si otro proceso ya la tomó.
    /// </summary>
    Task<bool> TryChangeStatusAsync(int taskId, string expectedStatus, string newStatus);
}

public class TaskRepository : Repository<TaskItem>, ITaskRepository
{
    public TaskRepository(ProductDbContext context) : base(context)
    {
    }

    public async Task<List<TaskItem>> GetAllOrderedAsync()
        => await DbSet.AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ThenByDescending(t => t.Id)
            .ToListAsync();

    public async Task<TaskItem?> GetOldestByStatusAsync(string status)
        => await DbSet.AsNoTracking()
            .Where(t => t.Status == status)
            .OrderBy(t => t.CreatedAt)   // 1° criterio: fecha de creación ascendente
            .ThenBy(t => t.Id)           // 2° criterio: si la fecha es igual, el Id
            .FirstOrDefaultAsync();

    public async Task<bool> TryChangeStatusAsync(int taskId, string expectedStatus, string newStatus)
    {
        // Se traduce a UN solo UPDATE en SQL:
        //   UPDATE Tasks SET Status = @nuevo, StartedAt = GETDATE() WHERE Id = @id AND Status = @esperado
        // Si dos procesos intentan tomar la misma tarea, solo a uno le afecta 1 fila;
        // el otro recibe 0 filas y no la ejecuta. Así se garantiza que no corra dos veces.
        var affectedRows = await DbSet
            .Where(t => t.Id == taskId && t.Status == expectedStatus)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(t => t.Status, newStatus)
                .SetProperty(t => t.StartedAt, (DateTime?)DateTime.Now));

        return affectedRows == 1;
    }
}
