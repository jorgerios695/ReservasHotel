namespace PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;

public class TarifaAdminDto
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public string NombreSede { get; set; } = string.Empty;
    public int AlojamientoId { get; set; }
    public string NombreAlojamiento { get; set; } = string.Empty;
    public int TemporadaId { get; set; }
    public string NombreTemporada { get; set; } = string.Empty;
    public int NumeroPersonasMin { get; set; }
    public int NumeroPersonasMax { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }
    public bool IsActive { get; set; }
}
