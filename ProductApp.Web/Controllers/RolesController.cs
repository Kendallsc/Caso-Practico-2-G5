using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Web.Security;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Roles. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (IRoleService). No conoce EF Core ni las entidades.
/// </summary>
// Solo usuarios con rol Administrator (Identity) pueden administrar esta tabla
[Authorize(Roles = AppRoles.Administrator)]
public class RolesController : Controller
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    // GET: Roles
    public async Task<IActionResult> Index()
    {
        return View(await _roleService.GetAllAsync());
    }

    // GET: Roles/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _roleService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Roles/Create
    public IActionResult Create()
    {
        return View(new RoleDto());
    }

    // POST: Roles/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoleDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _roleService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Rol creado(a) correctamente.";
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

    // GET: Roles/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _roleService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Roles/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RoleDto dto)
    {
        if (id != dto.RoleId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _roleService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Rol actualizado(a) correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
        }
        return View(dto);
    }

    // GET: Roles/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _roleService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Roles/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _roleService.DeleteAsync(id);
            TempData["Success"] = "Rol eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
