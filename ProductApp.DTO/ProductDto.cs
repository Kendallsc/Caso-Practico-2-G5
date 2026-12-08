using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Producto (tabla dbo.Products).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class ProductDto
{
    [Display(Name = "ID")]
    public int ProductId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Nombre")]
    public string? ProductName { get; set; }

    [Display(Name = "Inventario")]
    public int? InventoryId { get; set; }

    [Display(Name = "Proveedor")]
    public int? SupplierId { get; set; }

    [StringLength(1000, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Descripción")]
    public string? Description { get; set; }

    [Range(typeof(decimal), "0", "5", ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [Display(Name = "Calificación")]
    public decimal? Rating { get; set; }

    [Display(Name = "Categoría")]
    public int? CategoryId { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Última modificación")]
    public DateTime? LastModified { get; set; }

    [Display(Name = "Modificado por")]
    public string? ModifiedBy { get; set; }

    [Display(Name = "Creado por")]
    public string? CreatedBy { get; set; }

    // Campo de solo lectura para mostrar en pantalla (no se guarda)
    [Display(Name = "Categoría")]
    public string? CategoryName { get; set; }

    // Campo de solo lectura para mostrar en pantalla (no se guarda)
    [Display(Name = "Proveedor")]
    public string? SupplierName { get; set; }

    // Campo de solo lectura para mostrar en pantalla (no se guarda)
    [Display(Name = "Inventario")]
    public string? InventoryText { get; set; }
}
