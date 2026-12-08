using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>Contrato del servicio de Notificaciones. El controlador depende de esta interfaz, no de la clase.</summary>
public interface INotificationService : ICrudService<NotificationDto>
{
}
