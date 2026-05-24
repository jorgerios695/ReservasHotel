using System.Collections.Generic;
using MediatR;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAlojamientosPorSedeQuery : IRequest<IReadOnlyList<AlojamientoSelectDto>>
{
    public int SedeId { get; set; }
}
