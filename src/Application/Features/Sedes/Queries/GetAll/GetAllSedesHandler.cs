using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Sedes.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Sedes.Queries.GetAll;

public class GetAllSedesHandler : IRequestHandler<GetAllSedesQuery, Response<IEnumerable<SedeDto>>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public GetAllSedesHandler(
        IGenericRepository<Sede> sedeRepo,
        IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _sedeRepo = sedeRepo;
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<Response<IEnumerable<SedeDto>>> Handle(GetAllSedesQuery request, CancellationToken cancellationToken)
    {
        var sedes = await _sedeRepo.GetAllAsync(s => s.IsActive, ct: cancellationToken);
        var alojamientos = await _alojamientoRepo.GetAllAsync(a => a.IsActive, ct: cancellationToken);

        var dtos = sedes.Select(s => new SedeDto
        {
            Id             = s.Id,
            Nombre         = s.Nombre,
            Ciudad         = s.Ciudad,
            Descripcion    = s.Descripcion,
            TipoSede       = (int)s.TipoSede,
            CapacidadMaxima = s.CapacidadMaxima,
            Alojamientos   = alojamientos
                .Where(a => a.SedeId == s.Id)
                .Select(a => new AlojamientoDto
                {
                    Id              = a.Id,
                    Nombre          = a.Nombre,
                    Numero          = a.Numero,
                    Descripcion     = a.Descripcion,
                    TipoAlojamiento = (int)a.TipoAlojamiento,
                    CapacidadMaxima = a.CapacidadMaxima,
                    SedeId          = a.SedeId
                }).ToList()
        });

        return Response<IEnumerable<SedeDto>>.Ok(dtos);
    }
}
