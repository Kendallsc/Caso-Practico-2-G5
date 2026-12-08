using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Roles. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class RoleService : CrudService<Role, RoleDto>, IRoleService
{
    public RoleService(IRepository<Role> repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override RoleDto ToDto(Role e) => new()
    {
        RoleId = e.RoleId,
        RoleName = e.RoleName,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(RoleDto dto, Role e)
    {
        e.RoleName = dto.RoleName?.Trim();
    }

    protected override object GetKey(RoleDto d) => d.RoleId;

    protected override string GetDisplayText(RoleDto d) => d.RoleName ?? $"Rol #{d.RoleId}";
}
