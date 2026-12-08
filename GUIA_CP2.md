# Caso Práctico 2 — Guía del equipo

Background Tasks + Factory sobre la app del caso 1 (ProductApp).

## Cómo funciona (en una línea)

**Pantalla** (Persona 3) guarda una tarea `new` con los datos del producto en JSON →
**Procesador** (Persona 2) cada 10 s la toma, la pasa a `in progress` y llama al →
**ProductFactory** (Persona 1), que crea Category/Supplier/Product/Inventory en una transacción →
la tarea queda `completed` (con el ProductId) o `error` (con el mensaje y una fila en Notifications).

## Orden para subirlo a GitHub (cada uno en su rama)

| Orden | Quién | Rama | Archivos |
|---|---|---|---|
| 1 | Persona 2 | `feature/cp2-base` | Ver "Base compartida" |
| 2 | Persona 1 | `feature/cp2-factory` | Ver "Persona 1" |
| 3 | Persona 2 | `feature/cp2-processor` | Ver "Persona 2" |
| 4 | Persona 3 | `feature/cp2-tasks-ui` | Ver "Persona 3" |

Cada quien: `git checkout main` → `git pull` → `git checkout -b <rama>` → copia SUS archivos desde el zip →
`git add .` → `git commit -m "..."` → `git push -u origin <rama>` → Pull Request en GitHub → merge.

Los archivos `BusinessServiceCollectionExtensions.cs` y `RepositoryServiceCollectionExtensions.cs` los tocan
varias personas: cada una agrega SOLO su línea (están marcadas con `// Persona X`).

### Base compartida (Persona 2, primero)
- `database/CP2_cambios.sql` (ejecutarlo en LocalDB después de ProductDB.sql)
- `ProductApp.Repository/Entities/TaskItem.cs`
- `ProductApp.Repository/Data/ProductDbContext.cs` (solo el bloque de TaskItem)
- `ProductApp.Repository/Repositories/IRepository.cs` y `Repository.cs` (método `FirstOrDefaultAsync`)
- `ProductApp.DTO/BackgroundTaskStatus.cs`, `ProductTaskPayloadDto.cs`, `BackgroundTaskDto.cs`, `ProductCreationResultDto.cs`
- `ProductApp.Business/Factories/IProductFactory.cs`
- `ProductApp.Business/Interfaces/IBackgroundTaskService.cs`, `ITaskExecutionService.cs`

### Persona 1 — Factory e integridad
- `ProductApp.Business/Factories/ProductFactory.cs`
- `ProductApp.Repository/Repositories/UnitOfWork.cs` (transacciones)
- Línea `IUnitOfWork` en `RepositoryServiceCollectionExtensions.cs`
- Línea `IProductFactory` en `BusinessServiceCollectionExtensions.cs`

### Persona 2 — Procesador en segundo plano
- `ProductApp.Repository/Repositories/TaskRepository.cs`
- `ProductApp.Business/Services/TaskExecutionService.cs`
- `ProductApp.Business/Services/NotificationService.cs` (más recientes primero)
- `ProductApp.Web/BackgroundServices/TaskProcessorService.cs`
- `ProductApp.Web/Program.cs` (línea `AddHostedService`)
- Líneas `ITaskRepository` y `ITaskExecutionService` en los archivos de registro

### Persona 3 — Pantalla, formulario y seguridad
- `ProductApp.Business/Services/BackgroundTaskService.cs`
- `ProductApp.Web/Controllers/TasksController.cs`
- `ProductApp.Web/Views/Tasks/` (Index, _TaskTable, Create, Details)
- `ProductApp.Web/Security/AppRoles.cs` y `ProductApp.Web/Data/IdentitySeeder.cs`
- Cambio de rol `Admin` → `Administrator`: `UsersController.cs`, `RolesController.cs`, `_Layout.cshtml`, `_LoginPartial.cshtml`, `Home/Index.cshtml`
- Borrar: `TaskItemService.cs`, `ITaskItemService.cs`, `TaskItemDto.cs`, `Views/Tasks/Edit.cshtml`, `Views/Tasks/Delete.cshtml`
- Línea `IBackgroundTaskService` en `BusinessServiceCollectionExtensions.cs` (y quitar la de `ITaskItemService`)

## Para correrlo
1. Ejecutar `database/ProductDB.sql` y luego `database/CP2_cambios.sql` en `(localdb)\MSSQLLocalDB`.
2. Package Manager Console (proyecto `ProductApp.Web`), solo la primera vez:
   `Add-Migration InitialIdentity -Context ApplicationDbContext -OutputDir Data/Migrations` y
   `Update-Database -Context ApplicationDbContext`.
3. F5. Usuarios: `admin@productdb.com` / `Admin123!` (Administrator), `manager@productdb.com` / `Manager123!` (Manager),
   `user@productdb.com` / `User123!` (User).

## Qué explica cada uno en la presentación

**Persona 1 — Factory.** El procesador no sabe crear productos: le pasa los datos al Factory y recibe los Id.
El Factory decide el orden (Category → Supplier → Product → Inventory con ProductId) y lo hace en una
transacción: si falla un paso, Rollback y no queda nada a medias.

**Persona 2 — Procesador.** `BackgroundService` arranca con la app y corre aunque nadie tenga la pantalla abierta.
Cada 10 s toma la tarea `new` más vieja (CreatedAt y luego Id). El cambio a `in progress` es un solo
`UPDATE ... WHERE Status = 'new'`, así una tarea no se ejecuta dos veces. Cada tarea tiene su try/catch:
si falla queda en `error`, se registra en Notifications y se sigue con la siguiente.

**Persona 3 — Pantalla y seguridad.** Todos ven la lista; solo Administrator y Manager ven el botón, y además el
backend lo bloquea con `[Authorize(Roles = ...)]` aunque alguien escriba la URL a mano. La tabla se refresca
sola cada 5 s con `fetch`, y si falla muestra un aviso en vez de romper la página.

## Pruebas para la demo
1. Manager crea tarea con categoría y proveedor nuevos → `new` → `in progress` → `completed`.
2. Abrir el producto creado: tiene categoría, proveedor e inventario (Inventory.ProductId correcto).
3. Tarea con categoría "Snacks" y proveedor "Global Supplies" → se asocian, no se duplican.
4. Crear 3 tareas seguidas → se completan en orden de creación, una a la vez.
5. Repetir el producto de la prueba 3 → `error` + aparece en Notifications.
6. Una tarea con error seguida de una válida → la válida igual termina `completed`.
7. Tarea duplicada pero con categoría nueva "Prueba Rollback" → falla y la categoría NO quedó creada.
8. Crear tarea, cerrar la pestaña, esperar 20 s y volver → ya está `completed`.
9. Entrar como `user@productdb.com`: no ve el botón; ir a `/Tasks/Create` a mano → acceso denegado.
