namespace Planificacion.Application.Common.Behaviors;

using MediatR;
using System.Diagnostics;

/// <summary>
/// Behavior que registra todas las solicitudes y respuestas
/// Útil para auditoría y debugging
/// </summary>
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation($"[INICIO] {requestName}");

        try
        {
            var response = await next();

            stopwatch.Stop();
            _logger.LogInformation($"[ÉXITO] {requestName} - {stopwatch.ElapsedMilliseconds}ms");

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogError(ex, $"[ERROR] {requestName} - {stopwatch.ElapsedMilliseconds}ms");
            throw;
        }
    }
}
