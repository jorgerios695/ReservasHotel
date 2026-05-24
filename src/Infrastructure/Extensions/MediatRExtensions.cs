namespace PruebaTecnica.Infrastructure.Extensions;

using MediatR;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnica.Application.Common.Behaviors;
using PruebaTecnica.Application.Features.Auth.Commands.Login;

public static class MediatRExtensions
{
    public static IServiceCollection AddMediatRWithBehaviors(this IServiceCollection services)
    {
        services.AddMediatR(typeof(LoginHandler).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ExceptionHandlingBehavior<,>));

        return services;
    }
}
