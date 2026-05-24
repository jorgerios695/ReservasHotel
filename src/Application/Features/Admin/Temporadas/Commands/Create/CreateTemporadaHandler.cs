using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Create;

public class CreateTemporadaHandler : IRequestHandler<CreateTemporadaCommand, Response<int>>
{
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public CreateTemporadaHandler(IGenericRepository<Temporada> temporadaRepo)
    {
        _temporadaRepo = temporadaRepo;
    }

    public async Task<Response<int>> Handle(CreateTemporadaCommand request, CancellationToken cancellationToken)
    {
        var temporada = new Temporada
        {
            Nombre      = request.Nombre,
            Tipo        = (TipoTemporada)request.Tipo,
            FechaInicio = request.FechaInicio,
            FechaFin    = request.FechaFin,
            CreatedAt   = DateTime.UtcNow,
            IsActive    = true
        };

        var created = await _temporadaRepo.AddAsync(temporada, cancellationToken);
        return Response<int>.Ok(created.Id, "Temporada creada correctamente.", 201);
    }
}
