using System;
using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Create;

public class CreateTemporadaCommand : IRequest<Response<int>>
{
    public string Nombre { get; set; } = string.Empty;
    public int Tipo { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
}
