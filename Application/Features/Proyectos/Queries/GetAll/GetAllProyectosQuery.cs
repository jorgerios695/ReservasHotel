namespace Planificacion.Application.Features.Proyectos.Queries.GetAll;

using MediatR;
using Planificacion.Core.Results;

public class GetAllProyectosQuery : IRequest<Response<IEnumerable<ProyectoDto>>>
{
}

public class ProyectoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
    public int ResponsableId { get; set; }
    public DateTime CreatedAt { get; set; }
}
