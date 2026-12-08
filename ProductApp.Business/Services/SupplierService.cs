using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Proveedores. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class SupplierService : CrudService<Supplier, SupplierDto>, ISupplierService
{
    public SupplierService(IRepository<Supplier> repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override SupplierDto ToDto(Supplier e) => new()
    {
        SupplierId = e.SupplierId,
        SupplierName = e.SupplierName,
        ContactName = e.ContactName,
        ContactTitle = e.ContactTitle,
        Phone = e.Phone,
        Address = e.Address,
        City = e.City,
        Country = e.Country,
        LastModified = e.LastModified,
        ModifiedBy = e.ModifiedBy,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(SupplierDto dto, Supplier e)
    {
        e.SupplierName = dto.SupplierName?.Trim();
        e.ContactName = dto.ContactName?.Trim();
        e.ContactTitle = dto.ContactTitle?.Trim();
        e.Phone = dto.Phone?.Trim();
        e.Address = dto.Address?.Trim();
        e.City = dto.City?.Trim();
        e.Country = dto.Country?.Trim();
    }

    protected override object GetKey(SupplierDto d) => d.SupplierId;

    protected override string GetDisplayText(SupplierDto d) => d.SupplierName ?? $"Proveedor #{d.SupplierId}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(Supplier e, SupplierDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(Supplier e, SupplierDto dto, string user)
    {
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
    }
}
