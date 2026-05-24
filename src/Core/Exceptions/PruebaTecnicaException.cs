using System;
using System.Collections.Generic;

namespace PruebaTecnica.Core.Exceptions;

public class PruebaTecnicaException : Exception
{
	public int StatusCode { get; set; } = 500;
	public string ErrorCode { get; set; } = "INTERNAL_ERROR";

	public PruebaTecnicaException(string message, int statusCode = 500, string errorCode = "INTERNAL_ERROR")
		: base(message)
	{
		StatusCode = statusCode;
		ErrorCode = errorCode;
	}
}

public class AppValidationException : PruebaTecnicaException
{
	public Dictionary<string, string[]> Errors { get; set; }

	public AppValidationException(string message, Dictionary<string, string[]>? errors = null)
		: base(message, 400, "VALIDATION_ERROR")
	{
		Errors = errors ?? new();
	}
}

public class NotFoundException : PruebaTecnicaException
{
	public NotFoundException(string resource, int id)
		: base($"{resource} con ID {id} no encontrado", 404, "NOT_FOUND") { }
}

public class UnauthorizedException : PruebaTecnicaException
{
	public UnauthorizedException(string message = "No autorizado")
		: base(message, 401, "UNAUTHORIZED") { }
}

public class ForbiddenException : PruebaTecnicaException
{
	public ForbiddenException(string message = "Acceso prohibido")
		: base(message, 403, "FORBIDDEN") { }
}

public class ConflictException : PruebaTecnicaException
{
	public ConflictException(string message)
		: base(message, 409, "CONFLICT") { }
}

public class DatabaseException : PruebaTecnicaException
{
	public DatabaseException(string message, Exception? innerException = null)
		: base(message, 500, "DATABASE_ERROR") { }
}
