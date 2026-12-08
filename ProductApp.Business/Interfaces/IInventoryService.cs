using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>Contrato del servicio de Inventario. El controlador depende de esta interfaz, no de la clase.</summary>
public interface IInventoryService : ICrudService<InventoryDto>
{
}
