namespace ProductApp.Business.Exceptions;

/// <summary>
/// Error de regla de negocio (ej. correo duplicado, estado inválido, registro con dependencias).
/// El controlador la atrapa y muestra el mensaje al usuario en vez de una página de error.
/// </summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message)
    {
    }

    public BusinessException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
