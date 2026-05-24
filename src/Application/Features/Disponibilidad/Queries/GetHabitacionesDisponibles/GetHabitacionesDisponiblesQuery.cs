using System;
using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Disponibilidad.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Disponibilidad.Queries.GetHabitacionesDisponibles;

public class GetHabitacionesDisponiblesQuery : IRequest<Response<IEnumerable<HabitacionDisponibleDto>>>
{
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int? NumPersonas { get; set; }
}
