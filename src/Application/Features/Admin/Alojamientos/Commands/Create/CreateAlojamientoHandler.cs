using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Commands.Create;

public class CreateAlojamientoHandler : IRequestHandler<CreateAlojamientoCommand, Response<int>>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public CreateAlojamientoHandler(IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<Response<int>> Handle(CreateAlojamientoCommand request, CancellationToken cancellationToken)
    {
        var alojamiento = new Alojamiento
        {
            Nombre          = request.Nombre,
            Numero          = request.Numero,
            Descripcion     = request.Descripcion,
            TipoAlojamiento = (TipoAlojamiento)request.TipoAlojamiento,
            CapacidadMaxima = request.CapacidadMaxima,
            SedeId          = request.SedeId,
            CreatedAt       = DateTime.UtcNow,
            IsActive        = true
        };

        var created = await _alojamientoRepo.AddAsync(alojamiento, cancellationToken);
        return Response<int>.Ok(created.Id, "Alojamiento creado correctamente.", 201);
    }
}
