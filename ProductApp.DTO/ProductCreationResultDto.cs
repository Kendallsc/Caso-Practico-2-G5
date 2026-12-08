namespace ProductApp.DTO;

/// <summary>
/// Resultado del ProductFactory: los Id de todo lo que se creó o asoció.
/// </summary>
public record ProductCreationResultDto(int ProductId, int CategoryId, int SupplierId, int InventoryId);
