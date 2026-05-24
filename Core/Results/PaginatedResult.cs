namespace Planificacion.Core.Results;

using System.Text.Json.Serialization;

/// <summary>
/// Resultado paginado sin envolver en Response
/// Se usa directamente como resultado de query paginadas
/// </summary>
public class PaginatedResult<T>
{
    [JsonPropertyName("items")]
    public IEnumerable<T> Items { get; set; }

    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }

    [JsonPropertyName("pageNumber")]
    public int PageNumber { get; set; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }

    [JsonPropertyName("hasPreviousPage")]
    public bool HasPreviousPage => PageNumber > 1;

    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage => PageNumber < TotalPages;

    public PaginatedResult(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
    }

    public static PaginatedResult<T> Create(IEnumerable<T> items, int totalCount, int pageNumber, int pageSize)
    {
        return new PaginatedResult<T>(items, totalCount, pageNumber, pageSize);
    }

    public static PaginatedResult<T> Empty(int pageNumber = 1, int pageSize = 10)
    {
        return new PaginatedResult<T>(Enumerable.Empty<T>(), 0, pageNumber, pageSize);
    }
}

/// <summary>
/// Resultado de operación sin datos
/// </summary>
public class Result
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static Result Ok(string message = "Éxito", int statusCode = 200)
    {
        return new Result
        {
            Success = true,
            StatusCode = statusCode,
            Message = message
        };
    }

    public static Result Failure(string message, int statusCode = 500)
    {
        return new Result
        {
            Success = false,
            StatusCode = statusCode,
            Message = message
        };
    }
}

/// <summary>
/// Resultado genérico con datos
/// </summary>
public class Result<T>
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; }

    [JsonPropertyName("data")]
    public T Data { get; set; }

    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public static Result<T> Ok(T data, string message = "Éxito", int statusCode = 200)
    {
        return new Result<T>
        {
            Success = true,
            StatusCode = statusCode,
            Message = message,
            Data = data
        };
    }

    public static Result<T> Failure(string message, int statusCode = 500)
    {
        return new Result<T>
        {
            Success = false,
            StatusCode = statusCode,
            Message = message,
            Data = default
        };
    }
}
