using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Proveedores. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (ISupplierService). No conoce EF Core ni las entidades.
/// </summary>
// Requiere usuario autenticado (Identity)
[Authorize]
public class SuppliersController : Controller
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    // GET: Suppliers
    public async Task<IActionResult> Index()
    {
        return View(await _supplierService.GetAllAsync());
    }

    // GET: Suppliers/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _supplierService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Suppliers/Create
    public IActionResult Create()
    {
        return View(new SupplierDto());
    }

    // POST: Suppliers/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _supplierService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Proveedor creado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                // Errores de reglas de negocio se muestran en el resumen de validación
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(dto);
    }

    // GET: Suppliers/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _supplierService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Suppliers/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierDto dto)
    {
        if (id != dto.SupplierId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _supplierService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Proveedor actualizado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(dto);
    }

    // GET: Suppliers/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _supplierService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Suppliers/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _supplierService.DeleteAsync(id);
            TempData["Success"] = "Proveedor eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
