namespace ProductApp.Web.Security;

/// <summary>
/// Nombres de los roles de Identity, en un solo lugar para no escribirlos a mano.
/// </summary>
public static class AppRoles
{
    public const string Administrator = "Administrator";
    public const string Manager = "Manager";
    public const string User = "User";

    /// <summary>Roles que pueden crear Background Tasks (requerimiento 2.1.10).</summary>
    public const string CanCreateTasks = Administrator + "," + Manager;
}
