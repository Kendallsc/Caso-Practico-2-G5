using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Usuario (tabla dbo.Users).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class UserDto
{
    [Display(Name = "ID")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Usuario")]
    public string? Username { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
    [Display(Name = "Correo")]
    public string? Email { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Creado")]
    public DateTime? CreatedAt { get; set; }

    [Display(Name = "Activo")]
    public bool IsActive { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Última modificación")]
    public DateTime? LastModified { get; set; }

    [Display(Name = "Modificado por")]
    public string? ModifiedBy { get; set; }

    [Display(Name = "Rol")]
    public int? RoleId { get; set; }

    [Display(Name = "Última modificación por")]
    public string? LastModifiedBy { get; set; }

    // Campo de solo lectura para mostrar en pantalla (no se guarda)
    [Display(Name = "Rol")]
    public string? RoleName { get; set; }

    // Contraseña en texto plano que llega del formulario. Business la convierte a hash;
    // nunca se envía PasswordHash a la vista (por eso el DTO no lo incluye).
    [DataType(DataType.Password)]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener entre {2} y {1} caracteres.")]
    [Display(Name = "Contraseña")]
    public string? Password { get; set; }
}
