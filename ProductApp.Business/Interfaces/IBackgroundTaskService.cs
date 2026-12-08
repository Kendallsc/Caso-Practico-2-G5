using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>
/// Lo que usa la PANTALLA de tareas (Persona 3): listar, ver detalle y crear tareas.
/// </summary>
public interface IBackgroundTaskService
{
    Task<IEnumerable<BackgroundTaskDto>> GetAllAsync();

    Task<BackgroundTaskDto?> GetByIdAsync(int id);

    /// <summary>Guarda una tarea nueva en estado 'new' con los datos del producto en JSON.</summary>
    Task<int> CreateAsync(ProductTaskPayloadDto data, string? userName);
}
