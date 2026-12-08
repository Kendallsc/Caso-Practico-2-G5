namespace ProductApp.Repository.Repositories;

/// <summary>
/// Excepción propia de la capa de datos. Envuelve errores de EF Core/SQL Server
/// para que las capas superiores no dependan de esos detalles técnicos.
/// </summary>
public class RepositoryException : Exception
{
    public RepositoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
