namespace Planificacion.Application.Features.Proyectos.Commands.Delete;

using MediatR;

public class DeleteProyectoCommand : IRequest<DeleteProyectoResponse>
{
    public int Id { get; set; }

    public DeleteProyectoCommand(int id)
    {
        Id = id;
    }
}

public class DeleteProyectoResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "Proyecto eliminado exitosamente";
}
