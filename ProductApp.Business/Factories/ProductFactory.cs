using ProductApp.Business.Exceptions;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Factories;

/// <summary>
/// Implementación del patrón Factory para productos (sección 2.2 del caso).
///
/// Pasos, en este orden y dentro de una sola transacción:
///   1. Category  → se busca por nombre; si no existe, se crea.
///   2. Supplier  → se busca por nombre; si no existe, se crea.
///   3. Regla de negocio: no repetir un producto con el mismo nombre y proveedor.
///   4. Product   → se crea con los datos de la tarea (y los Id de 1 y 2).
///   5. Inventory → se crea y se le asigna el ProductId generado en el paso 4.
///   6. Se enlaza Product.InventoryID con el inventario creado.
/// Si cualquier paso falla → Rollback: no queda nada creado a medias (integridad de datos).
/// </summary>
public class ProductFactory : IProductFactory
{
    private readonly IRepository<Category> _categories;
    private readonly IRepository<Supplier> _suppliers;
    private readonly IRepository<Product> _products;
    private readonly IRepository<Inventory> _inventories;
    private readonly IUnitOfWork _unitOfWork;

    public ProductFactory(
        IRepository<Category> categories,
        IRepository<Supplier> suppliers,
        IRepository<Product> products,
        IRepository<Inventory> inventories,
        IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _suppliers = suppliers;
        _products = products;
        _inventories = inventories;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductCreationResultDto> CreateAsync(ProductTaskPayloadDto data, string createdBy)
    {
        // El Factory valida por su cuenta: no confía en que el formulario ya validó.
        Validate(data);

        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var category = await GetOrCreateCategoryAsync(data, createdBy);
            var supplier = await GetOrCreateSupplierAsync(data, createdBy);

            await EnsureProductIsNotDuplicatedAsync(data.ProductName, supplier);

            var product = await CreateProductAsync(data, category.CategoryId, supplier.SupplierId, createdBy);
            var inventory = await CreateInventoryAsync(data, product.ProductId, createdBy);

            // El script tiene la relación en los dos sentidos: Product.InventoryID e Inventory.ProductId
            product.InventoryId = inventory.InventoryId;
            await _products.SaveAsync();

            await _unitOfWork.CommitAsync();

            return new ProductCreationResultDto(product.ProductId, category.CategoryId, supplier.SupplierId, inventory.InventoryId);
        }
        catch (BusinessException)
        {
            await _unitOfWork.RollbackAsync();
            throw; // ya trae un mensaje claro
        }
        catch (RepositoryException ex)
        {
            await _unitOfWork.RollbackAsync();
            throw new BusinessException($"No se pudo crear el producto: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            await _unitOfWork.RollbackAsync();
            throw new BusinessException($"Error inesperado al crear el producto: {ex.Message}", ex);
        }
    }

    // ------------------------------------------------------------------ 1. Category

    private async Task<Category> GetOrCreateCategoryAsync(ProductTaskPayloadDto data, string user)
    {
        var name = data.CategoryName.Trim();

        // SQL Server compara sin distinguir mayúsculas, así que "snacks" encuentra "Snacks".
        var existing = await _categories.FirstOrDefaultAsync(c => c.CategoryName == name);
        if (existing != null)
            return existing; // se ASOCIA la existente

        var category = new Category
        {
            CategoryName = name,
            Description = data.CategoryDescription?.Trim(),
            LastModified = DateTime.Now,
            ModifiedBy = user
        };
        await _categories.AddAsync(category);
        await _categories.SaveAsync(); // genera el CategoryID (IDENTITY)
        return category;
    }

    // ------------------------------------------------------------------ 2. Supplier

    private async Task<Supplier> GetOrCreateSupplierAsync(ProductTaskPayloadDto data, string user)
    {
        var name = data.SupplierName.Trim();

        var existing = await _suppliers.FirstOrDefaultAsync(s => s.SupplierName == name);
        if (existing != null)
            return existing;

        var supplier = new Supplier
        {
            SupplierName = name,
            ContactName = data.ContactName?.Trim(),
            Phone = data.Phone?.Trim(),
            City = data.City?.Trim(),
            Country = data.Country?.Trim(),
            LastModified = DateTime.Now,
            ModifiedBy = user
        };
        await _suppliers.AddAsync(supplier);
        await _suppliers.SaveAsync(); // genera el SupplierID
        return supplier;
    }

    // ------------------------------------------------------------------ 3. Regla de negocio

    private async Task EnsureProductIsNotDuplicatedAsync(string productName, Supplier supplier)
    {
        var name = productName.Trim();
        var duplicated = await _products.AnyAsync(p => p.ProductName == name && p.SupplierId == supplier.SupplierId);
        if (duplicated)
            throw new BusinessException($"Ya existe el producto '{name}' del proveedor '{supplier.SupplierName}'.");
    }

    // ------------------------------------------------------------------ 4. Product

    private async Task<Product> CreateProductAsync(ProductTaskPayloadDto data, int categoryId, int supplierId, string user)
    {
        var product = new Product
        {
            ProductName = data.ProductName.Trim(),
            Description = data.Description?.Trim(),
            Rating = data.Rating,
            CategoryId = categoryId,
            SupplierId = supplierId,
            CreatedBy = user.Length > 100 ? user[..100] : user,
            LastModified = DateTime.Now,
            ModifiedBy = user
        };
        await _products.AddAsync(product);
        await _products.SaveAsync(); // genera el ProductID que necesita el inventario
        return product;
    }

    // ------------------------------------------------------------------ 5. Inventory

    private async Task<Inventory> CreateInventoryAsync(ProductTaskPayloadDto data, int productId, string user)
    {
        var inventory = new Inventory
        {
            ProductId = productId, // ← se asigna el Id generado del producto (requerimiento 2.2.5)
            UnitPrice = data.UnitPrice,
            UnitsInStock = data.UnitsInStock,
            DateAdded = DateTime.Now,
            LastUpdated = DateTime.Now,
            ModifiedBy = user
        };
        await _inventories.AddAsync(inventory);
        await _inventories.SaveAsync();
        return inventory;
    }

    // ------------------------------------------------------------------ Validaciones

    private static void Validate(ProductTaskPayloadDto data)
    {
        if (string.IsNullOrWhiteSpace(data.ProductName))
            throw new BusinessException("El nombre del producto es obligatorio.");
        if (string.IsNullOrWhiteSpace(data.CategoryName))
            throw new BusinessException("La categoría es obligatoria.");
        if (string.IsNullOrWhiteSpace(data.SupplierName))
            throw new BusinessException("El proveedor es obligatorio.");
        if (data.UnitPrice is null or < 0m)
            throw new BusinessException("El precio debe ser mayor o igual a 0.");
        if (data.UnitsInStock is null or < 0)
            throw new BusinessException("Las unidades en stock deben ser mayor o igual a 0.");
        if (data.Rating is < 0m or > 5m)
            throw new BusinessException("La calificación debe estar entre 0 y 5.");
    }
}
