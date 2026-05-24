namespace Planificacion.Core.Exceptions;

/// <summary>
/// Excepción base para la aplicación
/// </summary>
public class PlanificacionException : Exception
{
    public int StatusCode { get; set; } = 500;
    public string ErrorCode { get; set; } = "INTERNAL_ERROR";
    public Dictionary<string, object> Metadata { get; set; } = new();

    public PlanificacionException(string message, string errorCode = null, int statusCode = 500)
        : base(message)
    {
        ErrorCode = errorCode ?? "INTERNAL_ERROR";
        StatusCode = statusCode;
    }

    public PlanificacionException(string message, Exception innerException, string errorCode = null, int statusCode = 500)
        : base(message, innerException)
    {
        ErrorCode = errorCode ?? "INTERNAL_ERROR";
        StatusCode = statusCode;
    }
}

/// <summary>
/// Excepción para validaciones
/// </summary>
public class ValidationException : PlanificacionException
{
    public Dictionary<string, string[]> Errors { get; set; }

    public ValidationException(string message, Dictionary<string, string[]> errors = null)
        : base(message, "VALIDATION_ERROR", 400)
    {
        Errors = errors ?? new Dictionary<string, string[]>();
    }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("Una o más validaciones fallaron", "VALIDATION_ERROR", 400)
    {
        Errors = errors;
    }
}

/// <summary>
/// Excepción cuando no se encuentra un recurso
/// </summary>
public class NotFoundException : PlanificacionException
{
    public NotFoundException(string resourceName, int id)
        : base($"{resourceName} con ID {id} no encontrado", "NOT_FOUND", 404) { }

    public NotFoundException(string resourceName, string identifier)
        : base($"{resourceName} '{identifier}' no encontrado", "NOT_FOUND", 404) { }

    public NotFoundException(string message)
        : base(message, "NOT_FOUND", 404) { }
}

/// <summary>
/// Excepción para operaciones no autorizadas
/// </summary>
public class UnauthorizedException : PlanificacionException
{
    public UnauthorizedException(string message = "No autorizado")
        : base(message, "UNAUTHORIZED", 401) { }
}

/// <summary>
/// Excepción para acceso denegado
/// </summary>
public class ForbiddenException : PlanificacionException
{
    public ForbiddenException(string message = "Acceso denegado")
        : base(message, "FORBIDDEN", 403) { }
}

/// <summary>
/// Excepción para conflictos (duplicados, etc.)
/// </summary>
public class ConflictException : PlanificacionException
{
    public ConflictException(string message, string errorCode = "CONFLICT")
        : base(message, errorCode, 409) { }
}

/// <summary>
/// Excepción para operaciones inválidas
/// </summary>
public class InvalidOperationException : PlanificacionException
{
    public InvalidOperationException(string message, string errorCode = "INVALID_OPERATION")
        : base(message, errorCode, 400) { }
}

/// <summary>
/// Excepción para errores en la base de datos
/// </summary>
public class DatabaseException : PlanificacionException
{
    public DatabaseException(string message, Exception innerException = null)
        : base(message, "DATABASE_ERROR", 500) { }
}
