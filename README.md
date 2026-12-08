# ProductApp — Caso Práctico 2 (Programación Avanzada)

Aplicación **ASP.NET Core MVC (.NET 8)** construida sobre la base de datos **ProductDB** del profesor,
con **login y seguridad (ASP.NET Core Identity)**, arquitectura en capas y uso de **DTOs**.

## 1. Arquitectura

```
ProductApp.sln
│
├── ProductApp.Web          → Presentación (MVC): Controllers, Views, Identity (login/registro)
│      │  usa
│      ▼
├── ProductApp.Business     → Reglas de negocio + mapeo Entidad ↔ DTO (Services)
│      │  usa
│      ▼
├── ProductApp.Repository   → Acceso a datos: DbContext (scaffolding) + Entities + Repositorios
│
└── ProductApp.DTO          → Objetos de transferencia (los usan Web y Business)
```

**Flujo de una petición** (ej. editar un producto):

```
Vista (form) ──ProductDto──► ProductsController ──ProductDto──► ProductService
                                                                   │  MapToEntity (DTO → Product)
                                                                   │  reglas + auditoría
                                                                   ▼
                                                          IProductRepository ──► ProductDbContext ──► SQL Server
```

- **Web nunca usa entidades de EF**: los controladores y vistas solo conocen DTOs.
- **Business nunca usa el DbContext**: solo habla con interfaces `IRepository<T>`.
- **Repository** es la única capa que conoce EF Core y SQL Server.

## 2. Requisitos

- Visual Studio 2022 (17.8 o superior) con la carga de trabajo *ASP.NET y desarrollo web*
  (incluye **SQL Server Express LocalDB** y **SQL Server Object Explorer**)
- .NET 8 SDK

## 3. Pasos para ejecutar

### Paso 1 — Crear la base de datos desde Visual Studio
1. Abrir `ProductApp.sln`. En el Explorador de soluciones aparece la carpeta **database** con `ProductDB.sql`.
2. Menú **View → SQL Server Object Explorer**.
3. Expandir **SQL Server → (localdb)\MSSQLLocalDB**. Si no aparece: clic derecho en *SQL Server* → *Add SQL Server…* →
   *Server Name*: `(localdb)\MSSQLLocalDB` → *Connect*.
4. Abrir `database/ProductDB.sql` (doble clic) → botón **Connect** de la barra del editor (o `Ctrl+Shift+C`) →
   elegir `(localdb)\MSSQLLocalDB` → *Database*: `master`.
5. **Execute** (`Ctrl+Shift+E`). Al terminar, clic derecho en *Databases* → *Refresh*: debe aparecer **ProductDB** con sus tablas.

> El script es el del profe con un solo cambio: se quitaron las rutas `FILENAME = 'C:\Program Files\...SQLEXPRESS...'`
> del `CREATE DATABASE`, porque esa carpeta no existe en LocalDB. El script borra y vuelve a crear ProductDB,
> así que se puede ejecutar varias veces.

### Paso 2 — Cadena de conexión
Ya apunta a LocalDB en `ProductApp.Web/appsettings.json`:

```json
"ProductDBConnection": "Server=(localdb)\\MSSQLLocalDB;Database=ProductDB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Si prefieren SQL Server Express, cambien solo el `Server` por `.\\SQLEXPRESS`.
Tip: en SQL Server Object Explorer, clic derecho en ProductDB → *Properties* → *Connection string* muestra la cadena exacta.

### Paso 3 — Scaffolding (Database First) — *ya viene hecho*
Las entidades y el `ProductDbContext` en `ProductApp.Repository` ya están generados. Si el profe pide
que lo hagan en vivo, o para regenerarlos, en **Package Manager Console**:

- *Startup project*: `ProductApp.Web`
- *Default project* (combo de la consola): `ProductApp.Repository`

```powershell
Scaffold-DbContext "Name=ConnectionStrings:ProductDBConnection" Microsoft.EntityFrameworkCore.SqlServer `
  -OutputDir Entities -ContextDir Data -Context ProductDbContext `
  -Namespace ProductApp.Repository.Entities -ContextNamespace ProductApp.Repository.Data `
  -Tables Categories,Components,Inventory,Notifications,Products,Roles,Suppliers,Tasks,Users,UserActions,UserRoles `
  -NoOnConfiguring -Force
```

Después de regenerar:
1. Renombrar la clase `Task` → `TaskItem` (choca con `System.Threading.Tasks.Task` en todo el código async)
   y en el DbContext dejar `DbSet<TaskItem> Tasks` con `entity.ToTable("Tasks")`.
2. Se excluyen a propósito `__MigrationHistory` y `AspNet*`: son tablas de un proyecto viejo
   (ASP.NET MVC 5 / EF6) con una estructura distinta a la de Identity en .NET 8.

### Paso 4 — Crear las tablas de seguridad (Identity)
En **Package Manager Console** con *Default project* = `ProductApp.Web`:

```powershell
Add-Migration InitialIdentity -Context ApplicationDbContext -OutputDir Data/Migrations
Update-Database -Context ApplicationDbContext
```

Esto crea las tablas de Identity dentro de **ProductDB**, en el esquema **`[Identity]`**
(`Identity.AspNetUsers`, `Identity.AspNetRoles`, …), sin tocar las tablas `dbo.*` del profe.

> Siempre indicar `-Context ApplicationDbContext`: hay dos DbContext en la solución y el de
> ProductDB **no** se migra (es Database First).

### Paso 5 — Ejecutar
F5 sobre `ProductApp.Web`. Al arrancar se crean los roles **Admin** y **User** y este usuario:

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin@productdb.com` | `Admin123!` | Admin |

Los usuarios que se registren desde *Registrarse* pueden usar todo menos **Usuarios** y **Roles**
(esas pantallas son solo para el rol Admin).

## 4. Qué incluye

| Módulo | Tabla | Notas |
|---|---|---|
| Productos | `Products` | Dropdowns de Categoría, Proveedor e Inventario (FK reales) |
| Categorías | `Categories` | No se puede borrar si tiene productos (FK) → mensaje amigable |
| Proveedores | `Suppliers` | Validación de teléfono |
| Inventario | `Inventory` | Precio ≥ 0, stock ≥ 0, dropdown de producto |
| Componentes | `Components` | Llave `numeric(18,0)` → `decimal` en C# |
| Tareas | `Tasks` | Estado restringido a Pending / In Progress / Completed |
| Notificaciones | `Notifications` | `CreatedAt` automático |
| Usuarios (Admin) | `Users` | Contraseña → hash SHA-256; username y correo únicos |
| Roles (Admin) | `Roles` | |

Cada módulo tiene **Index, Details, Create, Edit y Delete**, validaciones en cliente y servidor,
mensajes de éxito/error y un buscador rápido en la tabla.

## 5. Puntos importantes para explicar / documentar

1. **Dos DbContext, dos estrategias.**
   `ProductDbContext` (Repository) es *Database First* — se genera desde la BD con scaffolding.
   `ApplicationDbContext` (Web) es *Code First* — Identity crea sus tablas con migraciones.

2. **Por qué el esquema `[Identity]`.** El script trae `dbo.AspNetUsers` con columnas de Identity 2
   (por ejemplo `LockoutEndDateUtc`), incompatibles con Identity de .NET 8 (`LockoutEnd`,
   `NormalizedUserName`…). Separarlas por esquema evita el conflicto sin borrar nada del profe.

3. **DTOs en vez de entidades.**
   - Las vistas no pueden modificar campos que no están en el DTO (protege contra *overposting*).
   - `UserDto` **no** tiene `PasswordHash`: la vista nunca ve el hash; recibe `Password` y Business lo convierte.
   - Los DTOs llevan las validaciones (`[Required]`, `[StringLength]`, `[Range]`) y nombres en español (`[Display]`).

4. **`CrudService<TEntity, TDto>` (patrón Template Method).** El flujo CRUD se escribe una sola vez;
   cada servicio solo define `ToDto`, `MapToEntity` y sus reglas (`ValidateAsync`, `OnCreating`, `OnUpdating`).

5. **Repositorio genérico + uno específico.** `IRepository<T>` se registra como genérico abierto
   (`AddScoped(typeof(IRepository<>), typeof(Repository<>))`). `ProductRepository` lo extiende para usar
   `Include()` y traer Categoría/Proveedor/Inventario en una sola consulta.

6. **Auditoría automática.** `LastModified`, `ModifiedBy`, `CreatedBy`, `CreatedAt`, `DateAdded`
   se llenan en Business con la fecha actual y el usuario logueado (`User.Identity.Name`). No aparecen
   en los formularios, así el usuario no puede falsificarlos.

7. **Manejo de errores por capas.** SQL Server lanza error 547 (FK) → `Repository` lo convierte en
   `RepositoryException` con mensaje claro → `Business` lo convierte en `BusinessException` →
   el controlador lo muestra con `TempData`/`ModelState`. Ninguna capa conoce los detalles técnicos de la de abajo.

8. **Seguridad.**
   - Política global en `Program.cs`: todo controlador requiere login (`AuthorizeFilter`), salvo Home (`[AllowAnonymous]`).
   - `Users` y `Roles` requieren `[Authorize(Roles = "Admin")]`.
   - Todos los POST llevan `[ValidateAntiForgeryToken]` (protección CSRF).
   - Bloqueo de cuenta tras 5 intentos fallidos.

9. **Cultura `en-US`.** Se fija en `Program.cs` para que los decimales (`2.99`) se envíen bien
   desde los formularios aunque Windows esté en español (donde el separador es la coma).

## 6. Limitaciones conocidas del script (para mencionarlas)

- `UserActions` y `UserRoles` **no tienen llave primaria** → EF Core las genera como *keyless*
  (`HasNoKey`) y no se puede hacer CRUD sobre ellas. Además `UserRoles` tiene la columna mal escrita `RoldID`.
- `Users.RoleID`, `Inventory.ProductId` y `Notifications.user_id` **no tienen FK** en la BD;
  el nombre del rol/producto se resuelve en Business (`EnrichAsync`).
- `Products.InventoryID` y `Inventory.ProductId` forman una relación duplicada/circular en el diseño original.
- Las contraseñas de `dbo.Users` usan SHA-256 sin *salt* (se respetó el formato existente);
  el login real del sistema usa Identity, que sí usa hash con *salt* (PBKDF2).
