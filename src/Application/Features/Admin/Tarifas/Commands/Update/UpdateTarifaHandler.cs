using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Update;

public class UpdateTarifaHandler : IRequestHandler<UpdateTarifaCommand, Response<int>>
{
    private readonly IGenericRepository<Tarifa> _tarifaRepo;

    public UpdateTarifaHandler(IGenericRepository<Tarifa> tarifaRepo)
    {
        _tarifaRepo = tarifaRepo;
    }

    public async Task<Response<int>> Handle(UpdateTarifaCommand request, CancellationToken cancellationToken)
    {
        var tarifa = await _tarifaRepo.GetByIdAsync(request.Id, cancellationToken);
        if (tarifa is null)
            throw new NotFoundException("Tarifa", request.Id);

        tarifa.SedeId                 = request.SedeId;
        tarifa.AlojamientoId          = request.AlojamientoId;
        tarifa.TemporadaId            = request.TemporadaId;
        tarifa.NumeroPersonasMin      = request.NumeroPersonasMin;
        tarifa.NumeroPersonasMax      = request.NumeroPersonasMax;
        tarifa.PrecioNoche            = request.PrecioNoche;
        tarifa.PrecioPersonaAdicional = request.PrecioPersonaAdicional;
        tarifa.UpdatedAt              = DateTime.UtcNow;

        await _tarifaRepo.UpdateAsync(tarifa, cancellationToken);
        return Response<int>.Ok(tarifa.Id, "Tarifa actualizada correctamente.");
    }
}
