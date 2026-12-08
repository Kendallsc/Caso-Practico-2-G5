using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Componentes. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (IComponentService). No conoce EF Core ni las entidades.
/// </summary>
// Requiere usuario autenticado (Identity)
[Authorize]
public class ComponentsController : Controller
{
    private readonly IComponentService _componentService;

    public ComponentsController(IComponentService componentService)
    {
        _componentService = componentService;
    }

    // GET: Components
    public async Task<IActionResult> Index()
    {
        return View(await _componentService.GetAllAsync());
    }

    // GET: Components/Details/5
    public async Task<IActionResult> Details(decimal? id)
    {
        if (id == null) return NotFound();

        var dto = await _componentService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Components/Create
    public IActionResult Create()
    {
        return View(new ComponentDto());
    }

    // POST: Components/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ComponentDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _componentService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Componente creado(a) correctamente.";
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

    // GET: Components/Edit/5
    public async Task<IActionResult> Edit(decimal? id)
    {
        if (id == null) return NotFound();

        var dto = await _componentService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Components/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(decimal id, ComponentDto dto)
    {
        if (id != dto.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _componentService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Componente actualizado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(dto);
    }

    // GET: Components/Delete/5
    public async Task<IActionResult> Delete(decimal? id)
    {
        if (id == null) return NotFound();

        var dto = await _componentService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Components/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(decimal id)
    {
        try
        {
            await _componentService.DeleteAsync(id);
            TempData["Success"] = "Componente eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
