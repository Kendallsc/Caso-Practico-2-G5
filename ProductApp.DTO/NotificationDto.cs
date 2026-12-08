using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Notificación (tabla dbo.Notifications).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class NotificationDto
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [Display(Name = "ID de usuario")]
    public int UserId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Mensaje")]
    public string? Message { get; set; }

    [Display(Name = "Leída")]
    public bool IsRead { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Fecha de creación")]
    public DateTime? CreatedAt { get; set; }
}
