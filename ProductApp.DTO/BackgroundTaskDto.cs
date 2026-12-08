using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// Lo que se muestra de una Background Task en la pantalla de tareas.
/// </summary>
public class BackgroundTaskDto
{
    [Display(Name = "ID")]
    public int Id { get; set; }

    [Display(Name = "Tarea")]
    public string? Name { get; set; }

    [Display(Name = "Estado")]
    public string Status { get; set; } = BackgroundTaskStatus.New;

    [Display(Name = "Creada")]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm:ss}")]
    public DateTime? CreatedAt { get; set; }

    [Display(Name = "Inicio")]
    [DisplayFormat(DataFormatString = "{0:HH:mm:ss}")]
    public DateTime? StartedAt { get; set; }

    [Display(Name = "Fin")]
    [DisplayFormat(DataFormatString = "{0:HH:mm:ss}")]
    public DateTime? CompletedAt { get; set; }

    [Display(Name = "Producto creado")]
    public int? ProductId { get; set; }

    [Display(Name = "Error")]
    public string? ErrorMessage { get; set; }

    [Display(Name = "Creada por")]
    public string? CreatedBy { get; set; }

    /// <summary>Datos del producto que se va a crear (se lee del JSON de Tasks.Payload).</summary>
    public ProductTaskPayloadDto? Payload { get; set; }
}
