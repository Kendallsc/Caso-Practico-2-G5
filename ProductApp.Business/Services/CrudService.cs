using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Servicio base genérico (patrón Template Method).
/// Implementa el flujo CRUD una sola vez y deja "ganchos" (métodos abstract/virtual)
/// para que cada servicio concreto defina su mapeo y sus reglas.
///
/// Flujo al crear:  Validate → MapToEntity → OnCreating (auditoría) → Add → Save
/// Flujo al editar: Validate → GetById → MapToEntity → OnUpdating → Save
/// </summary>
/// <typeparam name="TEntity">Entidad de EF Core (solo se usa dentro de Business/Repository).</typeparam>
/// <typeparam name="TDto">DTO que se expone hacia la capa Web.</typeparam>
public abstract class CrudService<TEntity, TDto> : ICrudService<TDto>
    where TEntity : class, new()
    where TDto : class
{
    protected const string DefaultUser = "System";

    protected readonly IRepository<TEntity> Repository;

    protected CrudService(IRepository<TEntity> repository)
    {
        Repository = repository;
    }

    // ------------------------------------------------------------------ Consultas

    public virtual async Task<IEnumerable<TDto>> GetAllAsync()
    {
        var entities = await Repository.GetAllAsync();
        var dtos = entities.Select(ToDto).ToList();
        await EnrichAsync(dtos);
        return dtos;
    }

    public virtual async Task<TDto?> GetByIdAsync(object id)
    {
        var entity = await Repository.GetByIdAsync(id);
        if (entity is null) return null;

        var dto = ToDto(entity);
        await EnrichAsync(new List<TDto> { dto });
        return dto;
    }

    public virtual async Task<IEnumerable<LookupDto>> GetLookupAsync()
    {
        var dtos = await GetAllAsync();
        return dtos
            .Select(d => new LookupDto { Value = GetKey(d).ToString() ?? string.Empty, Text = GetDisplayText(d) })
            .OrderBy(l => l.Text)
            .ToList();
    }

    // ------------------------------------------------------------------ Comandos

    public virtual async Task<TDto> CreateAsync(TDto dto, string? userName)
    {
        await ValidateAsync(dto, isNew: true);

        var entity = new TEntity();
        MapToEntity(dto, entity);
        OnCreating(entity, dto, ResolveUser(userName));

        await Repository.AddAsync(entity);
        await SaveAsync();

        return ToDto(entity); // ya incluye el Id generado por la BD (IDENTITY)
    }

    public virtual async Task UpdateAsync(object id, TDto dto, string? userName)
    {
        await ValidateAsync(dto, isNew: false);

        // Se trae la entidad con tracking: EF detecta solo los campos que cambian
        // y conserva los que el formulario no envía (auditoría, PasswordHash, etc.).
        var entity = await Repository.GetByIdAsync(id)
                     ?? throw new BusinessException("El registro que intenta modificar no existe.");

        MapToEntity(dto, entity);
        OnUpdating(entity, dto, ResolveUser(userName));

        await SaveAsync();
    }

    public virtual async Task DeleteAsync(object id)
    {
        var entity = await Repository.GetByIdAsync(id)
                     ?? throw new BusinessException("El registro que intenta eliminar no existe.");

        Repository.Delete(entity);
        await SaveAsync();
    }

    // ------------------------------------------------------------------ Ganchos para las clases hijas

    /// <summary>Convierte la entidad de EF en DTO.</summary>
    protected abstract TDto ToDto(TEntity entity);

    /// <summary>Copia al objeto entidad los campos editables del DTO.</summary>
    protected abstract void MapToEntity(TDto dto, TEntity entity);

    /// <summary>Devuelve la llave primaria del DTO (para dropdowns).</summary>
    protected abstract object GetKey(TDto dto);

    /// <summary>Texto que se muestra en un dropdown.</summary>
    protected abstract string GetDisplayText(TDto dto);

    /// <summary>Reglas de negocio extra antes de guardar. Lanza BusinessException si algo no cumple.</summary>
    protected virtual Task ValidateAsync(TDto dto, bool isNew) => Task.CompletedTask;

    /// <summary>Se ejecuta antes de insertar (ej. CreatedAt, CreatedBy).</summary>
    protected virtual void OnCreating(TEntity entity, TDto dto, string user) { }

    /// <summary>Se ejecuta antes de actualizar (ej. LastModified, ModifiedBy).</summary>
    protected virtual void OnUpdating(TEntity entity, TDto dto, string user) { }

    /// <summary>Completa datos de solo lectura del DTO (ej. nombre del rol a partir del RoleId).</summary>
    protected virtual Task EnrichAsync(IList<TDto> dtos) => Task.CompletedTask;

    // ------------------------------------------------------------------ Utilidades

    protected static string ResolveUser(string? userName)
        => string.IsNullOrWhiteSpace(userName) ? DefaultUser : userName;

    protected static string? Truncate(string? value, int maxLength)
        => value is null || value.Length <= maxLength ? value : value[..maxLength];

    /// <summary>Guarda y convierte errores de la capa de datos en errores de negocio.</summary>
    private async Task SaveAsync()
    {
        try
        {
            await Repository.SaveAsync();
        }
        catch (RepositoryException ex)
        {
            throw new BusinessException(ex.Message, ex);
        }
    }
}
