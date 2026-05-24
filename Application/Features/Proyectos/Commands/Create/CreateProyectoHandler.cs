namespace Planificacion.Application.Features.Proyectos.Commands.Create;

using MediatR;
using Mapster;
using Planificacion.Core.Entities;
using Planificacion.Core.Exceptions;
using Planificacion.Core.Results;
using Planificacion.Infrastructure.Persistence.Repositories;

public class CreateProyectoHandler : IRequestHandler<CreateProyectoCommand, Response<CreateProyectoResponse>>
{
    private readonly IGenericRepository<Proyecto> _repository;

    public CreateProyectoHandler(IGenericRepository<Proyecto> repository)
    {
        _repository = repository;
    }

    public async Task<Response<CreateProyectoResponse>> Handle(CreateProyectoCommand request, CancellationToken cancellationToken)
    {
        // Nota: Las validaciones se ejecutan automáticamente en ValidationBehavior
        // Si llegamos aquí, el objeto es válido

        var proyecto = request.Adapt<Proyecto>();
        proyecto.Estado = "Pendiente";
        proyecto.CreatedAt = DateTime.UtcNow;

        try
        {
            var id = await _repository.InsertAsync(proyecto);

            return Response<CreateProyectoResponse>.Ok(
                new CreateProyectoResponse
                {
                    Id = id,
                    Nombre = proyecto.Nombre
                },
                "Proyecto creado exitosamente",
                201
            );
        }
        catch (Exception ex)
        {
            throw new DatabaseException("Error al crear el proyecto", ex);
        }
    }
}
