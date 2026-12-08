using ProductApp.Business.Exceptions;
using ProductApp.Business.Factories;
using ProductApp.Business.Interfaces;

namespace ProductApp.Web.BackgroundServices;

/// <summary>
/// Procesador de Background Tasks (sección 2.1 del caso).
///
/// - Hereda de BackgroundService: .NET lo arranca junto con la aplicación y corre aunque
///   nadie tenga abierta la pantalla de tareas.
/// - Cada 10 segundos revisa la tabla Tasks y ejecuta TODAS las tareas 'new',
///   una por una (secuencial) y en orden FIFO.
/// - Para crear el producto llama al ProductFactory: este procesador NO sabe cómo se crea
///   un producto, solo coordina los estados de la tarea (separación de responsabilidades).
/// </summary>
public class TaskProcessorService : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(10);

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<TaskProcessorService> _logger;

    public TaskProcessorService(IServiceScopeFactory scopeFactory, ILogger<TaskProcessorService> logger)
    {
        // Un BackgroundService es Singleton, pero el DbContext y los servicios son Scoped.
        // Por eso no se inyectan directo: se pide un "scope" nuevo cada vez que se necesitan.
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Procesador de tareas iniciado. Revisa cada {Seconds} segundos.", Interval.TotalSeconds);

        // PeriodicTimer no "encima" ciclos: el siguiente tick se espera hasta que el actual termina.
        using var timer = new PeriodicTimer(Interval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                try
                {
                    await ProcessPendingTasksAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    // Un error general (ej. la BD no responde) no debe matar el procesador: se reintenta en 10 s.
                    _logger.LogError(ex, "Error general en el ciclo del procesador de tareas.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            // La aplicación se está apagando: salida normal.
        }
    }

    /// <summary>Ejecuta las tareas 'new' de una en una hasta que no queden pendientes.</summary>
    private async Task ProcessPendingTasksAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            // Un scope (y por lo tanto un DbContext limpio) POR TAREA:
            // si una tarea falla, sus datos a medias no se mezclan con la siguiente.
            using var scope = _scopeFactory.CreateScope();
            var execution = scope.ServiceProvider.GetRequiredService<ITaskExecutionService>();

            var task = await execution.ClaimNextAsync(); // new → in progress
            if (task == null)
                return; // no hay más tareas pendientes

            _logger.LogInformation("Tarea #{Id} iniciada: {Name}", task.Id, task.Name);

            try
            {
                if (task.Payload == null)
                    throw new BusinessException("La tarea no tiene datos de producto válidos.");

                var factory = scope.ServiceProvider.GetRequiredService<IProductFactory>();
                var result = await factory.CreateAsync(task.Payload, task.CreatedBy ?? "System");

                await execution.MarkCompletedAsync(task.Id, result.ProductId); // in progress → completed
                _logger.LogInformation("Tarea #{Id} completada. Producto creado: #{ProductId}", task.Id, result.ProductId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Tarea #{Id} terminó con error: {Message}", task.Id, ex.Message);

                // El error se guarda con un scope NUEVO: el DbContext de la tarea puede tener
                // entidades a medias (las del rollback) y no queremos que se guarden por accidente.
                using var errorScope = _scopeFactory.CreateScope();
                var errorExecution = errorScope.ServiceProvider.GetRequiredService<ITaskExecutionService>();
                await errorExecution.MarkErrorAsync(task.Id, ex.Message); // in progress → error + Notification
            }
            // El ciclo sigue: una tarea con error NO detiene a las siguientes.
        }
    }
}
