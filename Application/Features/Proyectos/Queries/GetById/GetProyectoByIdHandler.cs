namespace Planificacion.Application.Features.Proyectos.Queries.GetById;

using MediatR;
using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Infrastructure.Persistence.Repositories;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;

public class GetProyectoByIdHandler : IRequestHandler<GetProyectoByIdQuery, ProyectoDto?>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public GetProyectoByIdHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<ProyectoDto?> Handle(GetProyectoByIdQuery request, CancellationToken cancellationToken)
    {
        var proyecto = await _repository.GetByIdAsync(request.Id);
        return proyecto?.Adapt<ProyectoDto>();
    }
}
