using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Categorías. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (ICategoryService). No conoce EF Core ni las entidades.
/// </summary>
// Requiere usuario autenticado (Identity)
[Authorize]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;

    public CategoriesController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: Categories
    public async Task<IActionResult> Index()
    {
        return View(await _categoryService.GetAllAsync());
    }

    // GET: Categories/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _categoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Categories/Create
    public IActionResult Create()
    {
        return View(new CategoryDto());
    }

    // POST: Categories/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _categoryService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Categoría creado(a) correctamente.";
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

    // GET: Categories/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _categoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Categories/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryDto dto)
    {
        if (id != dto.CategoryId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _categoryService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Categoría actualizado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(dto);
    }

    // GET: Categories/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _categoryService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Categories/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _categoryService.DeleteAsync(id);
            TempData["Success"] = "Categoría eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
