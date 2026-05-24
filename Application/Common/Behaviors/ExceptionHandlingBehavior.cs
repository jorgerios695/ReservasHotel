namespace Planificacion.Application.Common.Behaviors;

using MediatR;
using Planificacion.Core.Exceptions;
using Planificacion.Core.Results;
using System.Reflection;

/// <summary>
/// Behavior que maneja excepciones en los handlers de MediatR
/// Se ejecuta automáticamente en todos los comandos y queries
/// </summary>
public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> _logger;

    public ExceptionHandlingBehavior(ILogger<ExceptionHandlingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error en {typeof(TRequest).Name}");
            return HandleException(ex);
        }
    }

    private TResponse HandleException(Exception ex)
    {
        var responseType = typeof(TResponse);

        // Si TResponse es Response<T>, extraer T
        if (responseType.IsGenericType && responseType.GetGenericTypeDefinition().Name.Contains("Response"))
        {
            var genericArg = responseType.GetGenericArguments()[0];
            var responseMethod = BuildResponseError(ex, genericArg);
            return (TResponse)responseMethod;
        }

        // Si TResponse es Response simple
        if (responseType.Name == "Response")
        {
            return (TResponse)(object)BuildResponse(ex);
        }

        // Para otros tipos, re-lanzar la excepción
        throw ex;
    }

    private object BuildResponseError(Exception ex, Type dataType)
    {
        var errorCode = "INTERNAL_ERROR";
        var statusCode = 500;
        var message = "Error interno del servidor";
        Dictionary<string, string[]> errors = null;

        switch (ex)
        {
            case ValidationException validationEx:
                statusCode = validationEx.StatusCode;
                errorCode = validationEx.ErrorCode;
                message = validationEx.Message;
                errors = validationEx.Errors;
                break;

            case NotFoundException notFoundEx:
                statusCode = 404;
                errorCode = notFoundEx.ErrorCode;
                message = notFoundEx.Message;
                break;

            case UnauthorizedException unAuthEx:
                statusCode = 401;
                errorCode = unAuthEx.ErrorCode;
                message = unAuthEx.Message;
                break;

            case ForbiddenException forbiddenEx:
                statusCode = 403;
                errorCode = forbiddenEx.ErrorCode;
                message = forbiddenEx.Message;
                break;

            case ConflictException conflictEx:
                statusCode = 409;
                errorCode = conflictEx.ErrorCode;
                message = conflictEx.Message;
                break;

            case PlanificacionException appEx:
                statusCode = appEx.StatusCode;
                errorCode = appEx.ErrorCode;
                message = appEx.Message;
                break;

            default:
                statusCode = 500;
                message = ex.Message;
                errorCode = "INTERNAL_ERROR";
                break;
        }

        // Construir respuesta genérica Response<T>
        var responseType = typeof(Response<>).MakeGenericType(dataType);
        var method = responseType.GetMethod("Error",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static,
            null,
            new[] { typeof(string), typeof(int), typeof(string) },
            null);

        return method.Invoke(null, new object[] { message, statusCode, null });
    }

    private Response BuildResponse(Exception ex)
    {
        var errorCode = "INTERNAL_ERROR";
        var statusCode = 500;
        var message = "Error interno del servidor";
        Dictionary<string, string[]> errors = null;

        switch (ex)
        {
            case ValidationException validationEx:
                return Response.ValidationError(validationEx.Errors, validationEx.Message);

            case NotFoundException notFoundEx:
                return Response.NotFound(notFoundEx.Message);

            case UnauthorizedException:
                return Response.Unauthorized();

            case ForbiddenException forbiddenEx:
                return Response.Error(forbiddenEx.Message, 403);

            case ConflictException conflictEx:
                return Response.Error(conflictEx.Message, 409);

            case PlanificacionException appEx:
                return Response.Error(appEx.Message, appEx.StatusCode);

            default:
                return Response.Error(ex.Message, 500);
        }
    }
}
