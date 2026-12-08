using System.Text.Json;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Servicio de la pantalla de tareas: crea tareas nuevas y las lista.
/// NO ejecuta nada: solo guarda la tarea en estado 'new'; el procesador en segundo plano la ejecuta después.
/// </summary>
public class BackgroundTaskService : IBackgroundTaskService
{
    private readonly ITaskRepository _tasks;

    public BackgroundTaskService(ITaskRepository tasks)
    {
        _tasks = tasks;
    }

    public async Task<IEnumerable<BackgroundTaskDto>> GetAllAsync()
    {
        var tasks = await _tasks.GetAllOrderedAsync();
        return tasks.Select(ToDto).ToList();
    }

    public async Task<BackgroundTaskDto?> GetByIdAsync(int id)
    {
        var task = await _tasks.GetByIdAsync(id);
        return task == null ? null : ToDto(task);
    }

    public async Task<int> CreateAsync(ProductTaskPayloadDto data, string? userName)
    {
        var user = string.IsNullOrWhiteSpace(userName) ? "System" : userName;

        var task = new TaskItem
        {
            Name = $"Crear producto: {data.ProductName.Trim()}",
            Description = $"Categoría: {data.CategoryName} | Proveedor: {data.SupplierName}",
            Status = BackgroundTaskStatus.New,
            Payload = JsonSerializer.Serialize(data), // todos los parámetros del producto
            CreatedAt = DateTime.Now,
            CreatedBy = user,
            LastModified = DateTime.Now,
            ModifiedBy = user
        };

        await _tasks.AddAsync(task);
        try
        {
            await _tasks.SaveAsync();
        }
        catch (RepositoryException ex)
        {
            throw new BusinessException($"No se pudo guardar la tarea: {ex.Message}", ex);
        }
        return task.Id;
    }

    /// <summary>Entidad → DTO. Si el JSON está dañado, Payload queda en null (el procesador lo marca como error).</summary>
    internal static BackgroundTaskDto ToDto(TaskItem t) => new()
    {
        Id = t.Id,
        Name = t.Name,
        Status = t.Status ?? BackgroundTaskStatus.New,
        CreatedAt = t.CreatedAt,
        StartedAt = t.StartedAt,
        CompletedAt = t.CompletedAt,
        ProductId = t.ProductId,
        ErrorMessage = t.ErrorMessage,
        CreatedBy = t.CreatedBy,
        Payload = ReadPayload(t.Payload)
    };

    private static ProductTaskPayloadDto? ReadPayload(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return null;
        try
        {
            return JsonSerializer.Deserialize<ProductTaskPayloadDto>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
