using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Componentes. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class ComponentService : CrudService<Component, ComponentDto>, IComponentService
{
    public ComponentService(IRepository<Component> repository)
        : base(repository)
    {
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override ComponentDto ToDto(Component e) => new()
    {
        Id = e.Id,
        Name = e.Name,
        Content = e.Content,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(ComponentDto dto, Component e)
    {
        e.Name = dto.Name ?? string.Empty;
        e.Content = dto.Content ?? string.Empty;
    }

    protected override object GetKey(ComponentDto d) => d.Id;

    protected override string GetDisplayText(ComponentDto d) => d.Name ?? d.Id.ToString();
}
