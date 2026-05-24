namespace Planificacion.Application.Features.Proyectos.Commands.Create;

using MediatR;
using Planificacion.Core.Results;

public class CreateProyectoCommand : IRequest<Response<CreateProyectoResponse>>
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public decimal Presupuesto { get; set; }
    public int ResponsableId { get; set; }
}

public class CreateProyectoResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}
