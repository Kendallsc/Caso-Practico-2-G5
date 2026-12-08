using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Productos. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (IProductService). No conoce EF Core ni las entidades.
/// </summary>
// Requiere usuario autenticado (Identity)
[Authorize]
public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly IInventoryService _inventoryService;
    private readonly ISupplierService _supplierService;
    private readonly ICategoryService _categoryService;

    public ProductsController(IProductService productService, IInventoryService inventoryService, ISupplierService supplierService, ICategoryService categoryService)
    {
        _productService = productService;
        _inventoryService = inventoryService;
        _supplierService = supplierService;
        _categoryService = categoryService;
    }

    // GET: Products
    public async Task<IActionResult> Index()
    {
        return View(await _productService.GetAllAsync());
    }

    // GET: Products/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _productService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Products/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new ProductDto());
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _productService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Producto creado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                // Errores de reglas de negocio se muestran en el resumen de validación
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        await LoadLookupsAsync(dto);
        return View(dto);
    }

    // GET: Products/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _productService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        await LoadLookupsAsync(dto);
        return View(dto);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductDto dto)
    {
        if (id != dto.ProductId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _productService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Producto actualizado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        await LoadLookupsAsync(dto);
        return View(dto);
    }

    // GET: Products/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _productService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _productService.DeleteAsync(id);
            TempData["Success"] = "Producto eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Carga los combos (dropdowns) de llaves foráneas para Create/Edit.</summary>
    private async Task LoadLookupsAsync(ProductDto? dto = null)
    {
        ViewData["InventoryId"] = new SelectList(await _inventoryService.GetLookupAsync(), "Value", "Text", dto?.InventoryId);
        ViewData["SupplierId"] = new SelectList(await _supplierService.GetLookupAsync(), "Value", "Text", dto?.SupplierId);
        ViewData["CategoryId"] = new SelectList(await _categoryService.GetLookupAsync(), "Value", "Text", dto?.CategoryId);
    }
}
