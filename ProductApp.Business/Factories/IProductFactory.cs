using ProductApp.DTO;

namespace ProductApp.Business.Factories;

/// <summary>
/// Patrón Factory: centraliza CÓMO se construye un producto con todas sus dependencias.
/// Quien lo usa (el procesador de tareas) solo dice "créame este producto" y no sabe
/// nada de categorías, proveedores, inventario ni transacciones.
/// </summary>
public interface IProductFactory
{
    /// <summary>
    /// Crea o asocia Category y Supplier, crea Product e Inventory (con su ProductId)
    /// dentro de UNA transacción. Si algo falla hace rollback y lanza BusinessException.
    /// </summary>
    Task<ProductCreationResultDto> CreateAsync(ProductTaskPayloadDto data, string createdBy);
}
