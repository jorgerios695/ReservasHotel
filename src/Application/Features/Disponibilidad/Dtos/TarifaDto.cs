using System;

namespace PruebaTecnica.Application.Features.Disponibilidad.Dtos;

public class TarifaDto
{
    public int TarifaId { get; set; }
    public int SedeId { get; set; }
    public string? NombreSede { get; set; }
    public string? Ciudad { get; set; }
    public int AlojamientoId { get; set; }
    public string? NombreAlojamiento { get; set; }
    public int NumeroAlojamiento { get; set; }
    public int TipoAlojamiento { get; set; }
    public int TemporadaId { get; set; }
    public string? NombreTemporada { get; set; }
    public int TipoTemporada { get; set; }
    public DateTime TemporadaInicio { get; set; }
    public DateTime TemporadaFin { get; set; }
    public int NumeroPersonasMin { get; set; }
    public int NumeroPersonasMax { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }
}
