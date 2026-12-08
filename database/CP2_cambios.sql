/* =====================================================================
   Caso Práctico 2 - Cambios a la base de datos ProductDB
   Ejecutar DESPUÉS de ProductDB.sql (desde SQL Server Object Explorer).

   La tabla dbo.Tasks ahora guarda las Background Tasks:
   - Payload      : JSON con todos los datos para crear el producto
   - ProductId    : producto que creó la tarea (cuando termina bien)
   - ErrorMessage : detalle del error (cuando termina en 'error')
   - StartedAt / CompletedAt : cuándo empezó y terminó de procesarse
   - CreatedBy    : usuario que creó la tarea
   ===================================================================== */
USE [ProductDB]
GO

IF COL_LENGTH('dbo.Tasks', 'Payload') IS NULL
BEGIN
    ALTER TABLE dbo.Tasks ADD
        Payload      NVARCHAR(MAX)  NULL,
        ProductId    INT            NULL,
        ErrorMessage NVARCHAR(1000) NULL,
        StartedAt    DATETIME       NULL,
        CompletedAt  DATETIME       NULL,
        CreatedBy    NVARCHAR(255)  NULL;
END
GO

/* Solo se permiten 4 estados: new, in progress, completed, error.
   Las tareas viejas del caso 1 no tienen datos de producto, así que:
   - las que estaban 'Completed' quedan como 'completed'
   - las demás quedan como 'error' (no se pueden procesar)            */
UPDATE dbo.Tasks
SET ErrorMessage = CASE WHEN Status = 'Completed' THEN NULL
                        ELSE 'Tarea del caso 1 sin datos de producto.' END,
    Status       = CASE WHEN Status = 'Completed' THEN 'completed' ELSE 'error' END,
    CreatedAt    = ISNULL(CreatedAt, GETDATE())
WHERE Payload IS NULL
  AND Status NOT IN ('new', 'in progress', 'completed', 'error');
GO

/* Índice para que el procesador encuentre rápido la siguiente tarea 'new' (FIFO) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Tasks_Status_CreatedAt')
    CREATE INDEX IX_Tasks_Status_CreatedAt ON dbo.Tasks (Status, CreatedAt, Id);
GO
