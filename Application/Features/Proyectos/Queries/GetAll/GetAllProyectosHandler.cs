namespace Planificacion.Application.Features.Proyectos.Queries.GetAll;

using MediatR;
using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Core.Results;
using Planificacion.Infrastructure.Persistence.Repositories;

public class GetAllProyectosHandler : IRequestHandler<GetAllProyectosQuery, Response<IEnumerable<ProyectoDto>>>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public GetAllProyectosHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<Response<IEnumerable<ProyectoDto>>> Handle(GetAllProyectosQuery request, CancellationToken cancellationToken)
    {
        var proyectos = await _repository.GetAllAsync();
        var dtos = proyectos.Adapt<IEnumerable<ProyectoDto>>();

        return Response<IEnumerable<ProyectoDto>>.Ok(
            dtos,
            "Proyectos obtenidos exitosamente"
        );
    }
}
