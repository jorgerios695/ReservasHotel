namespace PruebaTecnica.Application.Common.Behaviors;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using MediatR;
using PruebaTecnica.Core.Exceptions;
using AppValidationException = PruebaTecnica.Core.Exceptions.AppValidationException;

public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        var context = new ValidationContext<TRequest>(request);
        var failures = new Dictionary<string, string[]>();

        foreach (var validator in _validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            if (!result.IsValid)
            {
                foreach (var error in result.Errors)
                {
                    if (!failures.ContainsKey(error.PropertyName))
                        failures[error.PropertyName] = new string[] { };

                    var list = failures[error.PropertyName].ToList();
                    list.Add(error.ErrorMessage);
                    failures[error.PropertyName] = list.ToArray();
                }
            }
        }

        if (failures.Count > 0)
            throw new AppValidationException("Una o más validaciones fallaron", failures);

        return await next();
    }
}
