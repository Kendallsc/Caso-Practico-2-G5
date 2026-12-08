using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>Contrato del servicio de Tareas. El controlador depende de esta interfaz, no de la clase.</summary>
public interface ITaskItemService : ICrudService<TaskItemDto>
{
}
