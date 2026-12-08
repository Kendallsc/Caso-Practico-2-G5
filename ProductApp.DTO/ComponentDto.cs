using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Componente (tabla dbo.Components).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class ComponentDto
{
    [Display(Name = "ID")]
    public decimal Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(50, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Nombre")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(100, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Contenido")]
    public string? Content { get; set; }
}
