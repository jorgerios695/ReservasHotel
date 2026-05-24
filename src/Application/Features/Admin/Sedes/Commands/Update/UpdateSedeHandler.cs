using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Commands.Update;

public class UpdateSedeHandler : IRequestHandler<UpdateSedeCommand, Response<int>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;

    public UpdateSedeHandler(IGenericRepository<Sede> sedeRepo)
    {
        _sedeRepo = sedeRepo;
    }

    public async Task<Response<int>> Handle(UpdateSedeCommand request, CancellationToken cancellationToken)
    {
        var sede = await _sedeRepo.GetByIdAsync(request.Id, cancellationToken);
        if (sede is null)
            throw new NotFoundException("Sede", request.Id);

        sede.Nombre          = request.Nombre;
        sede.Ciudad          = request.Ciudad;
        sede.Descripcion     = request.Descripcion;
        sede.TipoSede        = (TipoSede)request.TipoSede;
        sede.CapacidadMaxima = request.CapacidadMaxima;
        sede.UpdatedAt       = DateTime.UtcNow;

        await _sedeRepo.UpdateAsync(sede, cancellationToken);
        return Response<int>.Ok(sede.Id, "Sede actualizada correctamente.");
    }
}
