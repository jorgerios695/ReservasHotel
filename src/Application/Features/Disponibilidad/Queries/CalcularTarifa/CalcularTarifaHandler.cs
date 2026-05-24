using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.CalcularTarifa;

public class CalcularTarifaHandler : IRequestHandler<CalcularTarifaQuery, Response<CalculoTarifaDto>>
{
    private readonly IReservaQueryService _queryService;

    public CalcularTarifaHandler(IReservaQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<Response<CalculoTarifaDto>> Handle(
        CalcularTarifaQuery request, CancellationToken cancellationToken)
    {
        var calculo = await _queryService.CalcularTarifaAsync(
            request.SedeId, request.AlojamientoId, request.NumHabitaciones,
            request.NumPersonas, request.FechaInicio, request.FechaFin);

        if (calculo is null || calculo.Mensaje != "OK")
            throw new AppValidationException(
                calculo?.Mensaje ?? "No se encontró tarifa para los parámetros indicados.");

        return Response<CalculoTarifaDto>.Ok(calculo);
    }
}
