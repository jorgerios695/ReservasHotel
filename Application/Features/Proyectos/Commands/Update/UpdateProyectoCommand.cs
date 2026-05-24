namespace Planificacion.Application.Features.Proyectos.Commands.Update;

using MediatR;

public class UpdateProyectoCommand : IRequest<UpdateProyectoResponse>
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Estado { get; set; } = string.Empty;
    public decimal Presupuesto { get; set; }
    public int ResponsableId { get; set; }
}

public class UpdateProyectoResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = "Proyecto actualizado exitosamente";
}
