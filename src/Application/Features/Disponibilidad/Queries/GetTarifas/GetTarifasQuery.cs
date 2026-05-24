using MediatR;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.GetTarifas;

public class GetTarifasQuery : IRequest<Response<PaginatedResult<TarifaDto>>>
{
    public int? SedeId        { get; set; }
    public int? TemporadaId   { get; set; }
    public int? NumPersonas   { get; set; }
    public int? AlojamientoId { get; set; }
    public int  PageNumber    { get; set; } = 1;
    public int  PageSize      { get; set; } = 10;
}
