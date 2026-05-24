using System;
using System.Collections.Generic;

namespace PruebaTecnica.Application.Features.Reservas.Dtos;

public class ReservaDto
{
    public int Id { get; set; }
    public int AlojamientoId { get; set; }
    public string NombreAlojamiento { get; set; } = string.Empty;
    public string NombreSede { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
    public decimal TotalCalculado { get; set; }
    public int Estado { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<DetalleReservaDto> Detalles { get; set; } = new();
}

public class DetalleReservaDto
{
    public int HabitacionId { get; set; }
    public string NombreHabitacion { get; set; } = string.Empty;
    public int NumeroHabitacion { get; set; }
}
