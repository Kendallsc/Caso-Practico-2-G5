using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Notificaciones. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class NotificationService : CrudService<Notification, NotificationDto>, INotificationService
{
    public NotificationService(IRepository<Notification> repository)
        : base(repository)
    {
    }

    /// <summary>Caso 2: las notificaciones más recientes primero, para ver los errores de las tareas arriba.</summary>
    public override async Task<IEnumerable<NotificationDto>> GetAllAsync()
        => (await base.GetAllAsync())
            .OrderByDescending(n => n.CreatedAt)
            .ThenByDescending(n => n.Id)
            .ToList();

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override NotificationDto ToDto(Notification e) => new()
    {
        Id = e.Id,
        UserId = e.UserId,
        Message = e.Message,
        IsRead = e.IsRead ?? false,
        CreatedAt = e.CreatedAt,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(NotificationDto dto, Notification e)
    {
        e.UserId = dto.UserId;
        e.Message = dto.Message ?? string.Empty;
        e.IsRead = dto.IsRead;
    }

    protected override object GetKey(NotificationDto d) => d.Id;

    protected override string GetDisplayText(NotificationDto d) => d.Message ?? d.Id.ToString();

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(Notification e, NotificationDto dto, string user)
    {
        e.CreatedAt = DateTime.Now;
    }
}
