using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Toggle;

public class ToggleTemporadaHandler : IRequestHandler<ToggleTemporadaCommand, Response<bool>>
{
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public ToggleTemporadaHandler(IGenericRepository<Temporada> temporadaRepo)
    {
        _temporadaRepo = temporadaRepo;
    }

    public async Task<Response<bool>> Handle(ToggleTemporadaCommand request, CancellationToken cancellationToken)
    {
        var temporada = await _temporadaRepo.GetByIdAsync(request.Id, cancellationToken);
        if (temporada is null)
            throw new NotFoundException("Temporada", request.Id);

        temporada.IsActive  = !temporada.IsActive;
        temporada.UpdatedAt = DateTime.UtcNow;

        await _temporadaRepo.UpdateAsync(temporada, cancellationToken);

        var message = temporada.IsActive ? "Temporada activada." : "Temporada desactivada.";
        return Response<bool>.Ok(temporada.IsActive, message);
    }
}
