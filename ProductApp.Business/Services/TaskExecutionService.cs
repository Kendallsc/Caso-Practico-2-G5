using ProductApp.Business.Interfaces;
using ProductApp.DTO;
using ProductApp.Repository.Entities;
using ProductApp.Repository.Repositories;

namespace ProductApp.Business.Services;

/// <summary>
/// Maneja el ciclo de estados de una tarea mientras la ejecuta el procesador:
///   new → in progress → completed | error
/// Los errores también se registran en la tabla Notifications (requerimiento 2.1.6).
/// </summary>
public class TaskExecutionService : ITaskExecutionService
{
    private readonly ITaskRepository _tasks;
    private readonly IRepository<Notification> _notifications;
    private readonly IRepository<User> _users;

    public TaskExecutionService(ITaskRepository tasks, IRepository<Notification> notifications, IRepository<User> users)
    {
        _tasks = tasks;
        _notifications = notifications;
        _users = users;
    }

    public async Task<BackgroundTaskDto?> ClaimNextAsync()
    {
        // Se repite por si otro proceso nos "gana" la tarea entre la consulta y el UPDATE
        while (true)
        {
            var next = await _tasks.GetOldestByStatusAsync(BackgroundTaskStatus.New);
            if (next == null) return null; // no hay tareas pendientes

            var claimed = await _tasks.TryChangeStatusAsync(next.Id, BackgroundTaskStatus.New, BackgroundTaskStatus.InProgress);
            if (claimed)
            {
                next.Status = BackgroundTaskStatus.InProgress;
                return BackgroundTaskService.ToDto(next);
            }
        }
    }

    public async Task MarkCompletedAsync(int taskId, int productId)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        if (task == null) return;

        task.Status = BackgroundTaskStatus.Completed;
        task.ProductId = productId;
        task.ErrorMessage = null;
        task.CompletedAt = DateTime.Now;
        task.LastModified = DateTime.Now;
        await _tasks.SaveAsync();
    }

    public async Task MarkErrorAsync(int taskId, string errorMessage)
    {
        var task = await _tasks.GetByIdAsync(taskId);
        if (task == null) return;

        task.Status = BackgroundTaskStatus.Error;
        task.ErrorMessage = Truncate(errorMessage, 1000);
        task.CompletedAt = DateTime.Now;
        task.LastModified = DateTime.Now;

        // Notifications.user_id es INT NOT NULL: se busca el usuario de dbo.Users con el mismo correo
        // que quien creó la tarea; si no existe se usa 0 (= sistema).
        var user = task.CreatedBy == null ? null : await _users.FirstOrDefaultAsync(u => u.Email == task.CreatedBy);

        await _notifications.AddAsync(new Notification
        {
            UserId = user?.UserId ?? 0,
            Message = Truncate($"Tarea #{task.Id} ({task.Name}) falló: {errorMessage}", 255),
            IsRead = false,
            CreatedAt = DateTime.Now
        });

        await _tasks.SaveAsync(); // guarda la tarea y la notificación juntas
    }

    private static string Truncate(string value, int max) => value.Length <= max ? value : value[..max];
}
