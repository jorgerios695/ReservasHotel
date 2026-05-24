using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Toggle;

public class ToggleAlojamientoHandler : IRequestHandler<ToggleAlojamientoCommand, Response<bool>>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public ToggleAlojamientoHandler(IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<Response<bool>> Handle(ToggleAlojamientoCommand request, CancellationToken cancellationToken)
    {
        var alojamiento = await _alojamientoRepo.GetByIdAsync(request.Id, cancellationToken);
        if (alojamiento is null)
            throw new NotFoundException("Alojamiento", request.Id);

        alojamiento.IsActive  = !alojamiento.IsActive;
        alojamiento.UpdatedAt = DateTime.UtcNow;

        await _alojamientoRepo.UpdateAsync(alojamiento, cancellationToken);

        var message = alojamiento.IsActive ? "Alojamiento activado." : "Alojamiento desactivado.";
        return Response<bool>.Ok(alojamiento.IsActive, message);
    }
}
