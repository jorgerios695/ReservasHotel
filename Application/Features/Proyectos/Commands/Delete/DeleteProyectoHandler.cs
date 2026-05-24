namespace Planificacion.Application.Features.Proyectos.Commands.Delete;

using MediatR;
using Planificacion.Core.Entities;
using Planificacion.Infrastructure.Persistence.Repositories;

public class DeleteProyectoHandler : IRequestHandler<DeleteProyectoCommand, DeleteProyectoResponse>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public DeleteProyectoHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<DeleteProyectoResponse> Handle(DeleteProyectoCommand request, CancellationToken cancellationToken)
    {
        var result = await _repository.DeleteAsync(request.Id);

        return new DeleteProyectoResponse
        {
            Success = result,
            Message = result ? "Proyecto eliminado exitosamente" : "Error al eliminar el proyecto"
        };
    }
}
