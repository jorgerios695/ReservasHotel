namespace PruebaTecnica.Application.Features.Disponibilidad.Dtos;

public class HabitacionDisponibleDto
{
    public int HabitacionId { get; set; }
    public string? NombreHabitacion { get; set; }
    public int NumeroHabitacion { get; set; }
    public string? Descripcion { get; set; }
    public int CapacidadPersonas { get; set; }
    public int AlojamientoId { get; set; }
    public string? NombreAlojamiento { get; set; }
    public int NumeroAlojamiento { get; set; }
    public int TipoAlojamiento { get; set; }
    public int? CapacidadAlojamiento { get; set; }
    public int SedeId { get; set; }
    public string? NombreSede { get; set; }
    public string? Ciudad { get; set; }
}
