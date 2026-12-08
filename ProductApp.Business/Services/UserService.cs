using System.Security.Cryptography;
using System.Text;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Lógica de negocio de Usuarios. Hereda el CRUD genérico de <see cref="CrudService{TEntity, TDto}"/>
/// y solo define el mapeo Entidad↔DTO y las reglas propias de esta entidad.
/// </summary>
public class UserService : CrudService<User, UserDto>, IUserService
{
    private readonly IRepository<Role> _roleRepository;

    public UserService(IRepository<User> repository, IRepository<Role> roleRepository)
        : base(repository)
    {
        _roleRepository = roleRepository;
    }

    /// <summary>Entidad (EF) → DTO.</summary>
    protected override UserDto ToDto(User e) => new()
    {
        UserId = e.UserId,
        Username = e.Username,
        Email = e.Email,
        CreatedAt = e.CreatedAt,
        IsActive = e.IsActive ?? false,
        LastModified = e.LastModified,
        ModifiedBy = e.ModifiedBy,
        RoleId = e.RoleId,
        LastModifiedBy = e.LastModifiedBy,
    };

    /// <summary>DTO → Entidad. Solo copia los campos editables (no la llave ni los campos de auditoría).</summary>
    protected override void MapToEntity(UserDto dto, User e)
    {
        e.Username = dto.Username?.Trim();
        e.Email = dto.Email?.Trim();
        e.IsActive = dto.IsActive;
        e.RoleId = dto.RoleId;
    }

    protected override object GetKey(UserDto d) => d.UserId;

    protected override string GetDisplayText(UserDto d) => d.Username ?? $"Usuario #{d.UserId}";

    /// <summary>Regla de negocio: campos de auditoría al crear.</summary>
    protected override void OnCreating(User e, UserDto dto, string user)
    {
        e.PasswordHash = HashPassword(dto.Password!);
        e.CreatedAt = DateTime.Now;
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
        e.LastModifiedBy = Truncate(user, 50);
    }

    /// <summary>Regla de negocio: campos de auditoría al modificar.</summary>
    protected override void OnUpdating(User e, UserDto dto, string user)
    {
        // Solo se cambia la contraseña si el usuario escribió una nueva
        if (!string.IsNullOrWhiteSpace(dto.Password))
            e.PasswordHash = HashPassword(dto.Password);
        e.LastModified = DateTime.Now;
        e.ModifiedBy = user;
        e.LastModifiedBy = Truncate(user, 50);
    }

    /// <summary>Validaciones de negocio que no se pueden expresar con DataAnnotations.</summary>
    protected override async Task ValidateAsync(UserDto dto, bool isNew)
    {
        if (isNew && string.IsNullOrWhiteSpace(dto.Password))
            throw new BusinessException("La contraseña es obligatoria al crear un usuario.");

        // Reglas de unicidad: no puede haber dos usuarios con el mismo username o correo
        if (await Repository.AnyAsync(u => u.Username == dto.Username && u.UserId != dto.UserId))
            throw new BusinessException($"El nombre de usuario '{dto.Username}' ya existe.");

        if (await Repository.AnyAsync(u => u.Email == dto.Email && u.UserId != dto.UserId))
            throw new BusinessException($"El correo '{dto.Email}' ya está registrado.");
    }

    protected override async Task EnrichAsync(IList<UserDto> dtos)
    {
        // Users.RoleID no tiene FK en la BD, así que se resuelve el nombre del rol manualmente
        var roles = (await _roleRepository.GetAllAsync()).ToDictionary(r => r.RoleId, r => r.RoleName);
        foreach (var d in dtos)
        {
            if (d.RoleId.HasValue && roles.TryGetValue(d.RoleId.Value, out var roleName))
                d.RoleName = roleName;
        }
    }

    /// <summary>
    /// Genera un hash SHA-256 en Base64 (mismo formato que los hashes existentes en la tabla Users).
    /// Nota: para producción se recomienda un algoritmo con salt (PBKDF2/BCrypt), como hace Identity.
    /// </summary>
    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }
}
