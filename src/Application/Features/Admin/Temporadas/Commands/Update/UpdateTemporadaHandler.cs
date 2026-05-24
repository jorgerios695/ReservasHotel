using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Update;

public class UpdateTemporadaHandler : IRequestHandler<UpdateTemporadaCommand, Response<int>>
{
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public UpdateTemporadaHandler(IGenericRepository<Temporada> temporadaRepo)
    {
        _temporadaRepo = temporadaRepo;
    }

    public async Task<Response<int>> Handle(UpdateTemporadaCommand request, CancellationToken cancellationToken)
    {
        var temporada = await _temporadaRepo.GetByIdAsync(request.Id, cancellationToken);
        if (temporada is null)
            throw new NotFoundException("Temporada", request.Id);

        temporada.Nombre      = request.Nombre;
        temporada.Tipo        = (TipoTemporada)request.Tipo;
        temporada.FechaInicio = request.FechaInicio;
        temporada.FechaFin    = request.FechaFin;
        temporada.UpdatedAt   = DateTime.UtcNow;

        await _temporadaRepo.UpdateAsync(temporada, cancellationToken);
        return Response<int>.Ok(temporada.Id, "Temporada actualizada correctamente.");
    }
}
