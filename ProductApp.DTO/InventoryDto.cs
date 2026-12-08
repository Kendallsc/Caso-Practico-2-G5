using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Inventario (tabla dbo.Inventory).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class InventoryDto
{
    [Display(Name = "ID")]
    public int InventoryId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    [Display(Name = "Precio unitario")]
    public decimal? UnitPrice { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [Range(0, int.MaxValue, ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [Display(Name = "Unidades en stock")]
    public int? UnitsInStock { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Última actualización")]
    public DateTime? LastUpdated { get; set; }

    [Display(Name = "Producto")]
    public int? ProductId { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Fecha de ingreso")]
    public DateTime? DateAdded { get; set; }

    [Display(Name = "Modificado por")]
    public string? ModifiedBy { get; set; }

    // Campo de solo lectura para mostrar en pantalla (no se guarda)
    [Display(Name = "Producto")]
    public string? ProductName { get; set; }
}
