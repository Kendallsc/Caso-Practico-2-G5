using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductApp.Business.Exceptions;
using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Web.Security;

namespace ProductApp.Web.Controllers;

/// <summary>
/// Pantalla de Background Tasks.
/// - Cualquier usuario autenticado puede VER las tareas y sus estados.
/// - Solo Administrator o Manager pueden CREAR tareas (validado aquí en el backend con [Authorize]).
/// - No hay Edit ni Delete: las tareas no se modifican a mano, solo las cambia el procesador.
/// </summary>
[Authorize]
public class TasksController : Controller
{
    private readonly IBackgroundTaskService _taskService;
    private readonly ICategoryService _categoryService;
    private readonly ISupplierService _supplierService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(IBackgroundTaskService taskService, ICategoryService categoryService,
        ISupplierService supplierService, ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _categoryService = categoryService;
        _supplierService = supplierService;
        _logger = logger;
    }

    // GET: Tasks
    public async Task<IActionResult> Index()
    {
        return View(await _taskService.GetAllAsync());
    }

    // GET: Tasks/List  → solo la tabla. La pantalla la pide cada 5 s para refrescar los estados.
    public async Task<IActionResult> List()
    {
        return PartialView("_TaskTable", await _taskService.GetAllAsync());
    }

    // GET: Tasks/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var dto = await _taskService.GetByIdAsync(id.Value);
        if (dto == null) return NotFound();

        return View(dto);
    }

    // GET: Tasks/Create
    [Authorize(Roles = AppRoles.CanCreateTasks)]
    public async Task<IActionResult> Create()
    {
        await LoadSuggestionsAsync();
        return View(new ProductTaskPayloadDto());
    }

    // POST: Tasks/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.CanCreateTasks)]
    public async Task<IActionResult> Create(ProductTaskPayloadDto dto)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var id = await _taskService.CreateAsync(dto, User.Identity?.Name);
                TempData["Success"] = $"Tarea #{id} creada. Se procesará automáticamente en los próximos segundos.";
                return RedirectToAction(nameof(Index));
            }
            catch (BusinessException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
            }
            catch (Exception ex)
            {
                // Error no esperado: se registra en el log y al usuario se le muestra un mensaje entendible
                _logger.LogError(ex, "Error al crear la tarea");
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado al guardar la tarea. Intente de nuevo.");
            }
        }

        await LoadSuggestionsAsync();
        return View(dto);
    }

    /// <summary>Nombres de categorías y proveedores existentes, para sugerirlos en el formulario.</summary>
    private async Task LoadSuggestionsAsync()
    {
        ViewBag.Categories = (await _categoryService.GetLookupAsync()).Select(l => l.Text).ToList();
        ViewBag.Suppliers = (await _supplierService.GetLookupAsync()).Select(l => l.Text).ToList();
    }
}
