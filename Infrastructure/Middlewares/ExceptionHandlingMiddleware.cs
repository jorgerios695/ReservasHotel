namespace Planificacion.Infrastructure.Middlewares;

using Planificacion.Core.Exceptions;
using Planificacion.Core.Results;
using System.Text.Json;

/// <summary>
/// Middleware global para manejar excepciones no capturadas
/// Convierte cualquier excepción a una respuesta JSON estándar
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Excepción no manejada: {ex.Message}");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var response = exception switch
        {
            ValidationException validationEx => Response.ValidationError(
                validationEx.Errors,
                validationEx.Message,
                context.TraceIdentifier
            ),

            NotFoundException notFoundEx => Response.NotFound(
                notFoundEx.Message,
                context.TraceIdentifier
            ),

            UnauthorizedException unAuthEx => new Response
            {
                Success = false,
                StatusCode = 401,
                Message = unAuthEx.Message,
                TraceId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            },

            ForbiddenException forbiddenEx => new Response
            {
                Success = false,
                StatusCode = 403,
                Message = forbiddenEx.Message,
                TraceId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            },

            ConflictException conflictEx => new Response
            {
                Success = false,
                StatusCode = 409,
                Message = conflictEx.Message,
                TraceId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            },

            PlanificacionException appEx => new Response
            {
                Success = false,
                StatusCode = appEx.StatusCode,
                Message = appEx.Message,
                TraceId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            },

            _ => new Response
            {
                Success = false,
                StatusCode = 500,
                Message = "Error interno del servidor",
                TraceId = context.TraceIdentifier,
                Timestamp = DateTime.UtcNow
            }
        };

        context.Response.StatusCode = response.StatusCode;

        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        return context.Response.WriteAsJsonAsync(response, options);
    }
}

/// <summary>
/// Extensión para agregar el middleware
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
