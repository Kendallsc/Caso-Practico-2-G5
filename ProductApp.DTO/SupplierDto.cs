using System.ComponentModel.DataAnnotations;

namespace ProductApp.DTO;

/// <summary>
/// DTO de Proveedor (tabla dbo.Suppliers).
/// Es el objeto que viaja entre Web y Business; las vistas y controladores nunca usan la entidad de EF.
/// Las validaciones (DataAnnotations) se ejecutan en el navegador y en el servidor (ModelState).
/// </summary>
public class SupplierDto
{
    [Display(Name = "ID")]
    public int SupplierId { get; set; }

    [Required(ErrorMessage = "El campo {0} es obligatorio.")]
    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Proveedor")]
    public string? SupplierName { get; set; }

    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Contacto")]
    public string? ContactName { get; set; }

    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Puesto del contacto")]
    public string? ContactTitle { get; set; }

    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Phone(ErrorMessage = "Formato de teléfono inválido.")]
    [Display(Name = "Teléfono")]
    public string? Phone { get; set; }

    [StringLength(1000, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [DataType(DataType.MultilineText)]
    [Display(Name = "Dirección")]
    public string? Address { get; set; }

    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "Ciudad")]
    public string? City { get; set; }

    [StringLength(255, ErrorMessage = "El campo {0} admite máximo {1} caracteres.")]
    [Display(Name = "País")]
    public string? Country { get; set; }

    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
    [Display(Name = "Última modificación")]
    public DateTime? LastModified { get; set; }

    [Display(Name = "Modificado por")]
    public string? ModifiedBy { get; set; }
}
