using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Rol (tabla dbo.Roles).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class RoleDto
{
    [Display(Name = "ID")]
    public int RoleId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Nombre del rol")]
    public string? RoleName { get; set; }
}
