namespace ProductApp.DTO;

/// <summary>
/// Los ÚNICOS 4 estados que puede tener una Background Task (requerimiento 2.1.7).
/// Ciclo: new → in progress → completed | error
/// Se usan constantes para no escribir los textos a mano en cada clase (evita errores de dedo).
/// </summary>
public static class BackgroundTaskStatus
{
    public const string New = "new";
    public const string InProgress = "in progress";
    public const string Completed = "completed";
    public const string Error = "error";
}
