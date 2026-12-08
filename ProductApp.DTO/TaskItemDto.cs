using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Tarea (tabla dbo.Tasks).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class TaskItemDto
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Nombre")]
    public string? Name { get; set; }

    [StringLength(1000, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(50, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Estado")]
    public string? Status { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Fecha límite")]
    public DateTime? DueDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Fecha de creación")]
    public DateTime? CreatedAt { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Última modificación")]
    public DateTime? LastModified { get; set; }

    [Display(Name = "Modificado por")]
    public string? ModifiedBy { get; set; }

    /// <summary>Estados válidos de una tarea (regla de negocio).</summary>
    public static readonly string[] Statuses = { "Pending", "In Progress", "Completed" };
}
