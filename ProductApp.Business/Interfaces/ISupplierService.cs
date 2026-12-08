using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>Contrato del servicio de Proveedores. El controlador depende de esta interfaz, no de la clase.</summary>
public interface ISupplierService : ICrudService<SupplierDto>
{
}
