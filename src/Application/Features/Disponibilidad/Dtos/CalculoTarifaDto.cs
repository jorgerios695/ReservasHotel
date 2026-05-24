namespace PruebaTecnica.Application.Features.Disponibilidad.Dtos;

public class CalculoTarifaDto
{
    public int TemporadaId { get; set; }
    public int NumNoches { get; set; }
    public int NumHabitaciones { get; set; }
    public int NumPersonas { get; set; }
    public int PersonasAdicionales { get; set; }
    public decimal PrecioNochePorHabitacion { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }
    public decimal TotalBase { get; set; }
    public decimal TotalAdicional { get; set; }
    public decimal TotalFinal { get; set; }
    public string? Mensaje { get; set; }
}
