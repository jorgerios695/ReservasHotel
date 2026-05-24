namespace PruebaTecnica.Application.Common.Behaviors;

using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var requestName = typeof(TRequest).Name;
        Console.WriteLine($"[INICIO] {requestName}");

        var stopwatch = Stopwatch.StartNew();

        try
        {
            var response = await next();
            stopwatch.Stop();
            Console.WriteLine($"[ÉXITO] {requestName} - {stopwatch.ElapsedMilliseconds}ms");
            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            Console.WriteLine($"[ERROR] {requestName} - {stopwatch.ElapsedMilliseconds}ms");
            Console.WriteLine($"Excepción: {ex.GetType().Name} - {ex.Message}");
            throw;
        }
    }
}
