using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Categorías. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class CategoryService : CrudService<Category, CategoryDto>, ICategoryService
{
    public CategoryService(IRepository<Category> repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override CategoryDto ToDto(Category e) => new()
    {
        CategoryId = e.CategoryId,
        CategoryName = e.CategoryName,
        Description = e.Description,
        LastModified = e.LastModified,
        ModifiedBy = e.ModifiedBy,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(CategoryDto dto, Category e)
    {
        e.CategoryName = dto.CategoryName?.Trim();
        e.Description = dto.Description?.Trim();
    }

    protected override object GetKey(CategoryDto d) => d.CategoryId;

    protected override string GetDisplayText(CategoryDto d) => d.CategoryName ?? $"Categoría #{d.CategoryId}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(Category e, CategoryDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(Category e, CategoryDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }
}
