using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Commands.Toggle;

public class ToggleSedeHandler : IRequestHandler<ToggleSedeCommand, Response<bool>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;

    public ToggleSedeHandler(IGenericRepository<Sede> sedeRepo)
    {
        _sedeRepo = sedeRepo;
    }

    public async Task<Response<bool>> Handle(ToggleSedeCommand request, CancellationToken cancellationToken)
    {
        var sede = await _sedeRepo.GetByIdAsync(request.Id, cancellationToken);
        if (sede is null)
            throw new NotFoundException("Sede", request.Id);

        sede.IsActive  = !sede.IsActive;
        sede.UpdatedAt = DateTime.UtcNow;

        await _sedeRepo.UpdateAsync(sede, cancellationToken);

        var message = sede.IsActive ? "Sede activada." : "Sede desactivada.";
        return Response<bool>.Ok(sede.IsActive, message);
    }
}
