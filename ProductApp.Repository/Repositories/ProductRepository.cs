using Microsoft.EntityFrameworkCore;
using ProductApp.Repository.Data;
using ProductApp.Repository.Entities;

namespace ProductApp.Repository.Repositories;

/// <summary>
/// Repositorio específico de productos. Ejemplo de cómo extender el repositorio genérico:
/// sobrescribe las consultas para traer Categoría, Proveedor e Inventario (Include = JOIN).
/// </summary>
public interface IProductRepository : IRepository<Product>
{
}

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(ProductDbContext context) : base(context)
    {
    }

    public override async Task<List<Product>> GetAllAsync()
        => await DbSet.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Inventory)
            .OrderBy(p => p.ProductName)
            .ToListAsync();

    public override async Task<Product?> GetByIdAsync(object id)
    {
        var productId = Convert.ToInt32(id);
        return await DbSet
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Inventory)
            .FirstOrDefaultAsync(p => p.ProductId == productId);
    }
}
