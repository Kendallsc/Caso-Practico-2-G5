using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>
/// Lo que usa el PROCESADOR en segundo plano (Persona 2) para mover las tareas por sus estados.
/// </summary>
public interface ITaskExecutionService
{
    /// <summary>
    /// Toma la siguiente tarea 'new' (FIFO) y la pasa a 'in progress'.
    /// Devuelve null si no hay tareas pendientes.
    /// </summary>
    Task<BackgroundTaskDto?> ClaimNextAsync();

    /// <summary>in progress → completed, guardando el producto creado.</summary>
    Task MarkCompletedAsync(int taskId, int productId);

    /// <summary>in progress → error, guardando el mensaje y registrándolo en Notifications.</summary>
    Task MarkErrorAsync(int taskId, string errorMessage);
}
