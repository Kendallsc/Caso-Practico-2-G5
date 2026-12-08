using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// Todos los datos necesarios para crear un producto (requerimiento 2.1.4).
/// El formulario de "Nueva tarea" llena este DTO y se guarda como JSON en la columna Tasks.Payload.
/// Luego el procesador lo lee y se lo pasa al ProductFactory.
/// </summary>
public class ProductTaskPayloadDto
{
    // ---------------- Producto ----------------
    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(255)]
    [Display(Name = "Nombre del producto")]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "5", ErrorMessage = "La calificación debe estar entre 0 y 5.")]
    [Display(Name = "Calificación (0-5)")]
    public decimal? Rating { get; set; }

    // ---------------- Categoría (se asocia si existe, si no se crea) ----------------
    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(255)]
    [Display(Name = "Categoría")]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Descripción de la categoría (solo si es nueva)")]
    public string? CategoryDescription { get; set; }

    // ---------------- Proveedor (se asocia si existe, si no se crea) ----------------
    [Required(ErrorMessage = "El proveedor es obligatorio.")]
    [StringLength(255)]
    [Display(Name = "Proveedor")]
    public string SupplierName { get; set; } = string.Empty;

    [StringLength(255)]
    [Display(Name = "Nombre del contacto")]
    public string? ContactName { get; set; }

    [StringLength(255)]
    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [StringLength(255)]
    [Display(Name = "Ciudad")]
    public string? City { get; set; }

    [StringLength(255)]
    [Display(Name = "País")]
    public string? Country { get; set; }

    // ---------------- Inventario ----------------
    [Required(ErrorMessage = "El precio es obligatorio.")]
    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El precio debe ser mayor o igual a 0.")]
    [Display(Name = "Precio unitario")]
    public decimal? UnitPrice { get; set; }

    [Required(ErrorMessage = "Las unidades en stock son obligatorias.")]
    [Range(0, int.MaxValue, ErrorMessage = "El stock debe ser mayor o igual a 0.")]
    [Display(Name = "Unidades en stock")]
    public int? UnitsInStock { get; set; }
}
