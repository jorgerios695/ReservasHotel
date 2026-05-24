namespace Planificacion.Infrastructure.Extensions;

using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Planificacion.Application.Common.Behaviors;

public static class MediatRExtensions
{
    /// <summary>
    /// Registra MediatR con behaviors personalizados para .NET Core 3.1
    /// </summary>
    public static IServiceCollection AddMediatRWithBehaviors(this IServiceCollection services)
    {
        // Registrar MediatR
        services.AddMediatR(typeof(MediatRExtensions).Assembly);

        // Registrar behaviors en orden
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));

        return services;
    }
}
