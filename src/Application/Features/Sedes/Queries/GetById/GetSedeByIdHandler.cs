using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Sedes.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Sedes.Queries.GetById;

public class GetSedeByIdHandler : IRequestHandler<GetSedeByIdQuery, Response<SedeDto>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public GetSedeByIdHandler(
        IGenericRepository<Sede> sedeRepo,
        IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _sedeRepo = sedeRepo;
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<Response<SedeDto>> Handle(GetSedeByIdQuery request, CancellationToken cancellationToken)
    {
        var sede = await _sedeRepo.GetByIdAsync(request.Id, cancellationToken);

        if (sede is null || !sede.IsActive)
            throw new NotFoundException("Sede", request.Id);

        var alojamientos = await _alojamientoRepo.GetAllAsync(
            a => a.SedeId == request.Id && a.IsActive, ct: cancellationToken);

        var dto = new SedeDto
        {
            Id              = sede.Id,
            Nombre          = sede.Nombre,
            Ciudad          = sede.Ciudad,
            Descripcion     = sede.Descripcion,
            TipoSede        = (int)sede.TipoSede,
            CapacidadMaxima = sede.CapacidadMaxima,
            Alojamientos    = alojamientos.Select(a => new AlojamientoDto
            {
                Id              = a.Id,
                Nombre          = a.Nombre,
                Numero          = a.Numero,
                Descripcion     = a.Descripcion,
                TipoAlojamiento = (int)a.TipoAlojamiento,
                CapacidadMaxima = a.CapacidadMaxima,
                SedeId          = a.SedeId
            }).ToList()
        };

        return Response<SedeDto>.Ok(dto);
    }
}
