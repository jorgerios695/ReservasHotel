using System;
using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Create;

public class CreateReservaCommand : IRequest<Response<ReservaDto>>
{
    public int AlojamientoId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
    public List<int> HabitacionIds { get; set; } = new();
    public int UsuarioId { get; set; }
    public string UsuarioEmail { get; set; } = string.Empty;
    public string UsuarioNombre { get; set; } = string.Empty;
}
