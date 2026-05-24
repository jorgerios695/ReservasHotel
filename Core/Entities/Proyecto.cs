namespace Planificacion.Core.Entities;

public class Proyecto : EntityBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime? FechaFin { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public decimal Presupuesto { get; set; }
    public int ResponsableId { get; set; }
}
