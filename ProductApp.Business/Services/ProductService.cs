using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Productos. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class ProductService : CrudService<Product, ProductDto>, IProductService
{
    public ProductService(IProductRepository repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override ProductDto ToDto(Product e) => new()
    {
        ProductId = e.ProductId,
        ProductName = e.ProductName,
        InventoryId = e.InventoryId,
        SupplierId = e.SupplierId,
        Description = e.Description,
        Rating = e.Rating,
        CategoryId = e.CategoryId,
        LastModified = e.LastModified,
        ModifiedBy = e.ModifiedBy,
        CreatedBy = e.CreatedBy,
        CategoryName = e.Category?.CategoryName,
        SupplierName = e.Supplier?.SupplierName,
        InventoryText = e.Inventory == null ? null : $"#{e.Inventory.InventoryId} | Precio: {e.Inventory.UnitPrice:N2} | Stock: {e.Inventory.UnitsInStock}",
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(ProductDto dto, Product e)
    {
        e.ProductName = dto.ProductName?.Trim();
        e.InventoryId = dto.InventoryId;
        e.SupplierId = dto.SupplierId;
        e.Description = dto.Description?.Trim();
        e.Rating = dto.Rating;
        e.CategoryId = dto.CategoryId;
    }

    protected override object GetKey(ProductDto d) => d.ProductId;

    protected override string GetDisplayText(ProductDto d) => d.ProductName ?? $"Producto #{d.ProductId}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(Product e, ProductDto dto, string user)
    {
        e.CreatedBy = Truncate(user, 100);
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(Product e, ProductDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }
}
