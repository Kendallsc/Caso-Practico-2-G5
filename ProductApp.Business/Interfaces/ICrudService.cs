using ProductApp.DTO;

namespace ProductApp.Business.Interfaces;

/// <summary>
/// Contrato CRUD común. Fíjese que SOLO usa DTOs: quien consuma Business nunca ve entidades de EF.
/// </summary>
public interface ICrudService<TDto> where TDto : class
{
    Task<IEnumerable<TDto>> GetAllAsync();

    Task<TDto?> GetByIdAsync(object id);

    /// <param name="userName">Usuario autenticado (para auditoría ModifiedBy/CreatedBy).</param>
    Task<TDto> CreateAsync(TDto dto, string? userName);

    Task UpdateAsync(object id, TDto dto, string? userName);

    Task DeleteAsync(object id);

    /// <summary>Lista Id/Texto para llenar dropdowns.</summary>
    Task<IEnumerable<LookupDto>> GetLookupAsync();
}
