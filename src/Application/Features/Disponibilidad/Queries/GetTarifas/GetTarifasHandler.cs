using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.GetTarifas;

public class GetTarifasHandler : IRequestHandler<GetTarifasQuery, Response<PaginatedResult<TarifaDto>>>
{
    private readonly IReservaQueryService _queryService;

    public GetTarifasHandler(IReservaQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<Response<PaginatedResult<TarifaDto>>> Handle(
        GetTarifasQuery request, CancellationToken cancellationToken)
    {
        var todas = (await _queryService.GetTarifasAsync(
            request.SedeId, request.TemporadaId,
            request.NumPersonas, request.AlojamientoId)).ToList();

        var total   = todas.Count;
        var items   = todas
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var paginated = PaginatedResult<TarifaDto>.Create(items, total, request.PageNumber, request.PageSize);
        return Response<PaginatedResult<TarifaDto>>.Ok(paginated);
    }
}
