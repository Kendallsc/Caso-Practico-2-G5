using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Inventario. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (IInventoryService). No conoce EF Core ni las entidades.
/// </summary>
// Requiere usuario autenticado (Identity)
[Authorize]
public class InventoryController : Controller
{
    private readonly IInventoryService _inventoryService;
    private readonly IProductService _productService;

    public InventoryController(IInventoryService inventoryService, IProductService productService)
    {
        _inventoryService = inventoryService;
        _productService = productService;
    }

    // GET: Inventory
    public async Task<IActionResult> Index()
    {
        return View(await _inventoryService.GetAllAsync());
    }

    // GET: Inventory/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _inventoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Inventory/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new InventoryDto());
    }

    // POST: Inventory/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(InventoryDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _inventoryService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Inventario creado(a) correctamente.";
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

    // GET: Inventory/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _inventoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        await LoadLookupsAsync(dto);
        return View(dto);
    }

    // POST: Inventory/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, InventoryDto dto)
    {
        if (id != dto.InventoryId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _inventoryService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Inventario actualizado(a) correctamente.";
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

    // GET: Inventory/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _inventoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Inventory/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _inventoryService.DeleteAsync(id);
            TempData["Success"] = "Inventario eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Carga los combos (dropdowns) de llaves foráneas para Create/Edit.</summary>
    private async Task LoadLookupsAsync(InventoryDto? dto = null)
    {
        ViewData["ProductId"] = new SelectList(await _productService.GetLookupAsync(), "Value", "Text", dto?.ProductId);
    }
}
