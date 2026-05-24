using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Commands.Create;

public class CreateSedeHandler : IRequestHandler<CreateSedeCommand, Response<int>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;

    public CreateSedeHandler(IGenericRepository<Sede> sedeRepo)
    {
        _sedeRepo = sedeRepo;
    }

    public async Task<Response<int>> Handle(CreateSedeCommand request, CancellationToken cancellationToken)
    {
        var sede = new Sede
        {
            Nombre          = request.Nombre,
            Ciudad          = request.Ciudad,
            Descripcion     = request.Descripcion,
            TipoSede        = (TipoSede)request.TipoSede,
            CapacidadMaxima = request.CapacidadMaxima,
            CreatedAt       = DateTime.UtcNow,
            IsActive        = true
        };

        var created = await _sedeRepo.AddAsync(sede, cancellationToken);
        return Response<int>.Ok(created.Id, "Sede creada correctamente.", 201);
    }
}
