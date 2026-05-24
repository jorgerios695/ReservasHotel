namespace Planificacion.Application.Features.Proyectos.Queries.GetPaginated;

using MediatR;
using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Core.Results;
using Planificacion.Infrastructure.Persistence.Repositories;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;

public class GetProyectosPaginadosHandler : IRequestHandler<GetProyectosPaginadosQuery, PaginatedResult<ProyectoDto>>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public GetProyectosPaginadosHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<PaginatedResult<ProyectoDto>> Handle(
        GetProyectosPaginadosQuery request,
        CancellationToken cancellationToken)
    {
        // Validar página
        var pageNumber = request.PageNumber > 0 ? request.PageNumber : 1;
        var pageSize = request.PageSize > 0 ? request.PageSize : 10;

        // Obtener todos (en una app real, usar paginación en BD)
        var proyectos = await _repository.GetAllAsync();

        // Ordenar
        var sorted = request.Descending
            ? proyectos.OrderByDescending(p => p.CreatedAt)
            : proyectos.OrderBy(p => p.CreatedAt);

        // Paginar
        var totalCount = sorted.Count();
        var items = sorted
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Adapt<IEnumerable<ProyectoDto>>();

        return PaginatedResult<ProyectoDto>.Create(
            items,
            totalCount,
            pageNumber,
            pageSize
        );
    }
}
