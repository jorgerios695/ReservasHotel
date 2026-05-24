namespace Planificacion.Application.Dtos;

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
