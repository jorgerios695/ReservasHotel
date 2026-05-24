using System;
using MediatR;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.CalcularTarifa;

public class CalcularTarifaQuery : IRequest<Response<CalculoTarifaDto>>
{
    public int SedeId { get; set; }
    public int AlojamientoId { get; set; }
    public int NumHabitaciones { get; set; }
    public int NumPersonas { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}
