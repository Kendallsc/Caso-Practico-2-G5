using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Inventario. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class InventoryService : CrudService<Inventory, InventoryDto>, IInventoryService
{
    private readonly IRepository<Product> _productRepository;

    public InventoryService(IRepository<Inventory> repository, IRepository<Product> productRepository)
        : base(repository)
    {
        _productRepository = productRepository;
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override InventoryDto ToDto(Inventory e) => new()
    {
        InventoryId = e.InventoryId,
        UnitPrice = e.UnitPrice,
        UnitsInStock = e.UnitsInStock,
        LastUpdated = e.LastUpdated,
        ProductId = e.ProductId,
        DateAdded = e.DateAdded,
        ModifiedBy = e.ModifiedBy,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(InventoryDto dto, Inventory e)
    {
        e.UnitPrice = dto.UnitPrice;
        e.UnitsInStock = dto.UnitsInStock;
        e.ProductId = dto.ProductId;
    }

    protected override object GetKey(InventoryDto d) => d.InventoryId;

    protected override string GetDisplayText(InventoryDto d) => $"#{d.InventoryId} | Precio: {d.UnitPrice:N2} | Stock: {d.UnitsInStock}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(Inventory e, InventoryDto dto, string user)
    {
        e.DateAdded = DateTime.Now;
        e.LastUpdated = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(Inventory e, InventoryDto dto, string user)
    {
        e.LastUpdated = DateTime.Now;
        e.ModifiedBy = user;
    }

    protected override async Task EnrichAsync(IList<InventoryDto> dtos)
    {
        // Inventory.ProductId no tiene FK en la BD, así que se resuelve el nombre del producto manualmente
        var products = (await _productRepository.GetAllAsync()).ToDictionary(p => p.ProductId, p => p.ProductName);
        foreach (var d in dtos)
        {
            if (d.ProductId.HasValue && products.TryGetValue(d.ProductId.Value, out var productName))
                d.ProductName = productName;
        }
    }
}
