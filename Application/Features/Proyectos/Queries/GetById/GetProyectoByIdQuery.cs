namespace Planificacion.Application.Features.Proyectos.Queries.GetById;

using MediatR;
using Planificacion.Application.Features.Proyectos.Queries.GetAll;

public class GetProyectoByIdQuery : IRequest<ProyectoDto?>
{
    public int Id { get; set; }

    public GetProyectoByIdQuery(int id)
    {
        Id = id;
    }
}
