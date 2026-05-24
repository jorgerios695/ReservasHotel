namespace PruebaTecnica.Core.Entities;

public class Tarifa : EntityBase
{
    public int SedeId { get; set; }
    public int AlojamientoId { get; set; }
    public int TemporadaId { get; set; }
    public int NumeroPersonasMin { get; set; }
    public int NumeroPersonasMax { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }

    public Sede Sede { get; set; }
    public Alojamiento Alojamiento { get; set; }
    public Temporada Temporada { get; set; }
}
