using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Commands.Toggle;

public class ToggleTarifaHandler : IRequestHandler<ToggleTarifaCommand, Response<bool>>
{
    private readonly IGenericRepository<Tarifa> _tarifaRepo;

    public ToggleTarifaHandler(IGenericRepository<Tarifa> tarifaRepo)
    {
        _tarifaRepo = tarifaRepo;
    }

    public async Task<Response<bool>> Handle(ToggleTarifaCommand request, CancellationToken cancellationToken)
    {
        var tarifa = await _tarifaRepo.GetByIdAsync(request.Id, cancellationToken);
        if (tarifa is null)
            throw new NotFoundException("Tarifa", request.Id);

        tarifa.IsActive  = !tarifa.IsActive;
        tarifa.UpdatedAt = DateTime.UtcNow;

        await _tarifaRepo.UpdateAsync(tarifa, cancellationToken);

        var message = tarifa.IsActive ? "Tarifa activada." : "Tarifa desactivada.";
        return Response<bool>.Ok(tarifa.IsActive, message);
    }
}
