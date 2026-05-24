namespace Planificacion.Core.Results;

using System.Text.Json.Serialization;

/// <summary>
/// Respuesta estándar de API
/// </summary>
public class Response<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("data")]
    public T Data { get; set; }

    [JsonPropertyName("errors")]
    public Dictionary<string, string[]> Errors { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("traceId")]
    public string TraceId { get; set; }

    // ✅ Respuesta exitosa
    public static Response<T> Ok(T data, string message = "Operación exitosa", int statusCode = 200)
    {
        return new Response<T>
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data,
            Errors = null
        };
    }

    // ❌ Error genérico
    public static Response<T> Error(string message, int statusCode = 500, string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Data = default,
            Errors = null,
            TraceId = traceId
        };
    }

    // ❌ Error de validación
    public static Response<T> ValidationError(Dictionary<string, string[]> errors, string message = "Validación fallida", string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = 400,
            Message = message,
            Data = default,
            Errors = errors,
            TraceId = traceId
        };
    }

    // ❌ Error no encontrado
    public static Response<T> NotFound(string message, string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = 404,
            Message = message,
            Data = default,
            Errors = null,
            TraceId = traceId
        };
    }

    // ❌ Error no autorizado
    public static Response<T> Unauthorized(string message = "No autorizado", string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = 401,
            Message = message,
            Data = default,
            Errors = null,
            TraceId = traceId
        };
    }

    // ❌ Acceso denegado
    public static Response<T> Forbidden(string message = "Acceso denegado", string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = 403,
            Message = message,
            Data = default,
            Errors = null,
            TraceId = traceId
        };
    }

    // ❌ Conflicto
    public static Response<T> Conflict(string message, string traceId = null)
    {
        return new Response<T>
        {
            Success = false,
            StatusCode = 409,
            Message = message,
            Data = default,
            Errors = null,
            TraceId = traceId
        };
    }
}

/// <summary>
/// Respuesta sin datos genéricos
/// </summary>
public class Response
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("errors")]
    public Dictionary<string, string[]> Errors { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [JsonPropertyName("traceId")]
    public string TraceId { get; set; }

    public static Response Ok(string message = "Operación exitosa", int statusCode = 200)
    {
        return new Response
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Errors = null
        };
    }

    public static Response Error(string message, int statusCode = 500, string traceId = null)
    {
        return new Response
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Errors = null,
            TraceId = traceId
        };
    }

    public static Response ValidationError(Dictionary<string, string[]> errors, string message = "Validación fallida", string traceId = null)
    {
        return new Response
        {
            Success = false,
            StatusCode = 400,
            Message = message,
            Errors = errors,
            TraceId = traceId
        };
    }

    public static Response NotFound(string message, string traceId = null)
    {
        return new Response
        {
            Success = false,
            StatusCode = 404,
            Message = message,
            Errors = null,
            TraceId = traceId
        };
    }
}
