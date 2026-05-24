namespace Planificacion.Application.Common.Behaviors;

using FluentValidation;
using MediatR;
using Planificacion.Core.Exceptions;

/// <summary>
/// Behavior que ejecuta validadores de FluentValidation
/// Se ejecuta automáticamente antes de los handlers
/// Si la validación falla, lanza ValidationException
/// </summary>
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // Si no hay validadores, continuar
        if (!_validators.Any())
            return await next();

        // Ejecutar todos los validadores
        var context = new ValidationContext<TRequest>(request);
        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken))
        );

        // Agrupar errores
        var failures = validationResults
            .Where(r => !r.IsValid)
            .SelectMany(r => r.Errors)
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());

        // Si hay errores, lanzar excepción
        if (failures.Any())
        {
            throw new ValidationException(
                "Una o más validaciones fallaron",
                failures
            );
        }

        return await next();
    }
}
