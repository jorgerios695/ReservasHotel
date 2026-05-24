using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Update;

public class UpdateAlojamientoHandler : IRequestHandler<UpdateAlojamientoCommand, Response<int>>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public UpdateAlojamientoHandler(IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<Response<int>> Handle(UpdateAlojamientoCommand request, CancellationToken cancellationToken)
    {
        var alojamiento = await _alojamientoRepo.GetByIdAsync(request.Id, cancellationToken);
        if (alojamiento is null)
            throw new NotFoundException("Alojamiento", request.Id);

        alojamiento.Nombre          = request.Nombre;
        alojamiento.Numero          = request.Numero;
        alojamiento.Descripcion     = request.Descripcion;
        alojamiento.TipoAlojamiento = (TipoAlojamiento)request.TipoAlojamiento;
        alojamiento.CapacidadMaxima = request.CapacidadMaxima;
        alojamiento.SedeId          = request.SedeId;
        alojamiento.UpdatedAt       = DateTime.UtcNow;

        await _alojamientoRepo.UpdateAsync(alojamiento, cancellationToken);
        return Response<int>.Ok(alojamiento.Id, "Alojamiento actualizado correctamente.");
    }
}
