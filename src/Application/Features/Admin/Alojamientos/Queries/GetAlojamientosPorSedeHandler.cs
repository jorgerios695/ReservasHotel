using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAlojamientosPorSedeHandler
    : IRequestHandler<GetAlojamientosPorSedeQuery, IReadOnlyList<AlojamientoSelectDto>>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;

    public GetAlojamientosPorSedeHandler(IGenericRepository<Alojamiento> alojamientoRepo)
    {
        _alojamientoRepo = alojamientoRepo;
    }

    public async Task<IReadOnlyList<AlojamientoSelectDto>> Handle(
        GetAlojamientosPorSedeQuery request, CancellationToken cancellationToken)
    {
        var alojamientos = await _alojamientoRepo.GetAllAsync(
            predicate: a => a.SedeId == request.SedeId && a.IsActive,
            orderBy: q => q.OrderBy(a => a.Numero),
            ct: cancellationToken);

        return alojamientos
            .Select(a => new AlojamientoSelectDto { Id = a.Id, Nombre = a.Nombre })
            .ToList();
    }
}
