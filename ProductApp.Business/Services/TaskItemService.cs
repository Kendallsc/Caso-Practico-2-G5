using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Tareas. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class TaskItemService : CrudService<TaskItem, TaskItemDto>, ITaskItemService
{
    public TaskItemService(IRepository<TaskItem> repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override TaskItemDto ToDto(TaskItem e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Description = e.Description,
        Status = e.Status,
        DueDate = e.DueDate,
        CreatedAt = e.CreatedAt,
        LastModified = e.LastModified,
        ModifiedBy = e.ModifiedBy,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(TaskItemDto dto, TaskItem e)
    {
        e.Name = dto.Name?.Trim();
        e.Description = dto.Description?.Trim();
        e.Status = dto.Status?.Trim();
        e.DueDate = dto.DueDate;
    }

    protected override object GetKey(TaskItemDto d) => d.Id;

    protected override string GetDisplayText(TaskItemDto d) => d.Name ?? $"Tarea #{d.Id}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(TaskItem e, TaskItemDto dto, string user)
    {
        e.CreatedAt = DateTime.Now;
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(TaskItem e, TaskItemDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Validaciones de negocio que no se pueden expresar con DataAnnotations.</summary>
    protected override Task ValidateAsync(TaskItemDto dto, bool isNew)
    {
        if (!TaskItemDto.Statuses.Contains(dto.Status))
            throw new BusinessException($"Estado inválido. Valores permitidos: {string.Join(", ", TaskItemDto.Statuses)}.");
        return Task.CompletedTask;
    }
}
