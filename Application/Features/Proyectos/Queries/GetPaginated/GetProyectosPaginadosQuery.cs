namespace Planificacion.Application.Features.Proyectos.Queries.GetPaginated;

using MediatR;
using Planificacion.Core.Results;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;

public class GetProyectosPaginadosQuery : IRequest<PaginatedResult<ProyectoDto>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string OrderBy { get; set; } = "CreatedAt";
    public bool Descending { get; set; } = true;
}
