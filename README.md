# Caso Práctico 2 - Programación Avanzada (SC-601)

Universidad Fidélitas

## Integrantes

- Sebastián Álvarez
- Kendall Salguero
- Jorge Ignacio Pasilla

## Descripción

Aplicación web en ASP.NET Core MVC (.NET 8) desarrollada sobre la base de datos ProductDB.

La aplicación permite administrar productos, categorías, proveedores, inventario, notificaciones, usuarios y roles. Tiene inicio de sesión y control de acceso por roles con ASP.NET Core Identity.

El proyecto está organizado en capas:

- **ProductApp.Web**: controladores y vistas (MVC).
- **ProductApp.Business**: lógica de negocio y servicios.
- **ProductApp.Repository**: acceso a datos con Entity Framework Core (scaffolding de ProductDB).
- **ProductApp.DTO**: objetos para transferir datos entre capas.

Además incluye un módulo de **Background Tasks**: los usuarios con rol Administrator o Manager crean tareas con los datos de un producto, y un proceso en segundo plano las ejecuta cada 10 segundos. Para crear el producto se usa el patrón **Factory**, que crea o asocia la categoría y el proveedor, y crea el producto y su inventario dentro de una transacción. Si una tarea falla, el error se registra en Notifications.

## Cómo ejecutar

1. Ejecutar `database/ProductDB.sql` y después `database/CP2_cambios.sql` en `(localdb)\MSSQLLocalDB`.
2. En la Package Manager Console (proyecto `ProductApp.Web`): `Update-Database -Context ApplicationDbContext`
3. Ejecutar el proyecto `ProductApp.Web`.

Usuarios de prueba:

| Usuario | Contraseña | Rol |
|---|---|---|
| admin@productdb.com | Admin123! | Administrator |
| manager@productdb.com | Manager123! | Manager |
| user@productdb.com | User123! | User |
