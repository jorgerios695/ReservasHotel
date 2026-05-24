namespace PruebaTecnica.Application.Common.Behaviors;

using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

public class ExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
    {
        return await next();
    }
}
