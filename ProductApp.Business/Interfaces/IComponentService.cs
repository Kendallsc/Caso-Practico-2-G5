using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>Contrato del servicio de Componentes. El controlador depende de esta interfaz, no de la clase.</summary>
public interface IComponentService : ICrudService<ComponentDto>
{
}
