using System;
using System.Collections.Generic;

namespace PruebaTecnica.Core.Results;

public class Response<T>
{
	public bool Success { get; set; }
	public int StatusCode { get; set; }
	public string? Message { get; set; }
	public T? Data { get; set; }
	public Dictionary<string, string[]>? Errors { get; set; }
	public DateTime Timestamp { get; set; }
	public string? TraceId { get; set; }

	public static Response<T> Ok(T data, string message = "Operación exitosa", int statusCode = 200)
		=> new()
		{
			Success = true,
			StatusCode = statusCode,
			Message = message,
			Data = data,
			Timestamp = DateTime.UtcNow
		};

	public static Response<T> Error(string message, int statusCode = 500)
		=> new()
		{
			Success = false,
			StatusCode = statusCode,
			Message = message,
			Timestamp = DateTime.UtcNow
		};

	public static Response<T> ValidationError(Dictionary<string, string[]> errors, string message = "Una o más validaciones fallaron")
		=> new()
		{
			Success = false,
			StatusCode = 400,
			Message = message,
			Errors = errors,
			Timestamp = DateTime.UtcNow
		};

	public static Response<T> NotFound(string message)
		=> Error(message, 404);

	public static Response<T> Unauthorized(string message = "No autorizado")
		=> Error(message, 401);

	public static Response<T> Forbidden(string message = "Acceso prohibido")
		=> Error(message, 403);

	public static Response<T> Conflict(string message)
		=> Error(message, 409);
}

public class Response
{
	public bool Success { get; set; }
	public int StatusCode { get; set; }
	public string? Message { get; set; }
	public Dictionary<string, string[]>? Errors { get; set; }
	public DateTime Timestamp { get; set; }
	public string? TraceId { get; set; }

	public static Response Ok(string message = "Operación exitosa", int statusCode = 200)
		=> new()
		{
			Success = true,
			StatusCode = statusCode,
			Message = message,
			Timestamp = DateTime.UtcNow
		};

	public static Response Error(string message, int statusCode = 500)
		=> new()
		{
			Success = false,
			StatusCode = statusCode,
			Message = message,
			Timestamp = DateTime.UtcNow
		};

	public static Response ValidationError(Dictionary<string, string[]> errors, string message = "Una o más validaciones fallaron")
		=> new()
		{
			Success = false,
			StatusCode = 400,
			Message = message,
			Errors = errors,
			Timestamp = DateTime.UtcNow
		};
}
