using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.GetHabitacionesDisponibles;

public class GetHabitacionesDisponiblesHandler
    : IRequestHandler<GetHabitacionesDisponiblesQuery, Response<IEnumerable<HabitacionDisponibleDto>>>
{
    private readonly IReservaQueryService _queryService;

    public GetHabitacionesDisponiblesHandler(IReservaQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<Response<IEnumerable<HabitacionDisponibleDto>>> Handle(
        GetHabitacionesDisponiblesQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<HabitacionDisponibleDto> result = request.NumPersonas.HasValue
            ? await _queryService.GetHabitacionesDisponiblesPorPersonasAsync(
                request.FechaInicio, request.FechaFin, request.NumPersonas.Value)
            : await _queryService.GetHabitacionesDisponiblesAsync(
                request.FechaInicio, request.FechaFin);

        return Response<IEnumerable<HabitacionDisponibleDto>>.Ok(result);
    }
}
