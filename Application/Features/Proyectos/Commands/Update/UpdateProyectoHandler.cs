namespace Planificacion.Application.Features.Proyectos.Commands.Update;

using MediatR;
using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Infrastructure.Persistence.Repositories;

public class UpdateProyectoHandler : IRequestHandler<UpdateProyectoCommand, UpdateProyectoResponse>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public UpdateProyectoHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<UpdateProyectoResponse> Handle(UpdateProyectoCommand request, CancellationToken cancellationToken)
    {
        var proyecto = await _repository.GetByIdAsync(request.Id);

        if (proyecto == null)
            return new UpdateProyectoResponse
            {
                Success = false,
                Message = $"Proyecto con id {request.Id} no encontrado"
            };

        var updatedProyecto = request.Adapt(proyecto);
        updatedProyecto.UpdatedAt = DateTime.UtcNow;

        var result = await _repository.UpdateAsync(updatedProyecto);

        return new UpdateProyectoResponse
        {
            Success = result,
            Message = result ? "Proyecto actualizado exitosamente" : "Error al actualizar el proyecto"
        };
    }
}
