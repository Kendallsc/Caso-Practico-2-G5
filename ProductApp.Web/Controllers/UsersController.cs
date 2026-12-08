using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Web.Security;

namespace ProductApp.Web.Controllers;

/// <summary>
/// CRUD de Usuarios. El controlador solo coordina: recibe/envía DTOs y delega
/// toda la lógica a la capa Business (IUserService). No conoce EF Core ni las entidades.
/// </summary>
// Solo usuarios con rol Administrator (Identity) pueden administrar esta tabla
[Authorize(Roles = AppRoles.Administrator)]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;

    public UsersController(IUserService userService, IRoleService roleService)
    {
        _userService = userService;
        _roleService = roleService;
    }

    // GET: Users
    public async Task<IActionResult> Index()
    {
        return View(await _userService.GetAllAsync());
    }

    // GET: Users/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _userService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Users/Create
    public async Task<IActionResult> Create()
    {
        await LoadLookupsAsync();
        return View(new UserDto());
    }

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UserDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                await _userService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = "Usuario creado(a) correctamente.";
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

    // GET: Users/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _userService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        await LoadLookupsAsync(dto);
        return View(dto);
    }

    // POST: Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UserDto dto)
    {
        if (id != dto.UserId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                await _userService.UpdateAsync(id, dto, User.Identity?.Name);
                TempData["Success"] = "Usuario actualizado(a) correctamente.";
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

    // GET: Users/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _userService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // POST: Users/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _userService.DeleteAsync(id);
            TempData["Success"] = "Usuario eliminado(a) correctamente.";
        }
        catch (BusinessException ex)
        {
            // Ej.: no se puede borrar porque otros registros dependen de este (FK)
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    /// <summary>Carga los combos (dropdowns) de llaves foráneas para Create/Edit.</summary>
    private async Task LoadLookupsAsync(UserDto? dto = null)
    {
        ViewData["RoleId"] = new SelectList(await _roleService.GetLookupAsync(), "Value", "Text", dto?.RoleId);
    }
}
