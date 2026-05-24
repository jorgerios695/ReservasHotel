using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Create;

public class CreateTarifaHandler : IRequestHandler<CreateTarifaCommand, Response<int>>
{
    private readonly IGenericRepository<Tarifa> _tarifaRepo;

    public CreateTarifaHandler(IGenericRepository<Tarifa> tarifaRepo)
    {
        _tarifaRepo = tarifaRepo;
    }

    public async Task<Response<int>> Handle(CreateTarifaCommand request, CancellationToken cancellationToken)
    {
        var tarifa = new Tarifa
        {
            SedeId                 = request.SedeId,
            AlojamientoId          = request.AlojamientoId,
            TemporadaId            = request.TemporadaId,
            NumeroPersonasMin      = request.NumeroPersonasMin,
            NumeroPersonasMax      = request.NumeroPersonasMax,
            PrecioNoche            = request.PrecioNoche,
            PrecioPersonaAdicional = request.PrecioPersonaAdicional,
            CreatedAt              = DateTime.UtcNow,
            IsActive               = true
        };

        var created = await _tarifaRepo.AddAsync(tarifa, cancellationToken);
        return Response<int>.Ok(created.Id, "Tarifa creada correctamente.", 201);
    }
}
