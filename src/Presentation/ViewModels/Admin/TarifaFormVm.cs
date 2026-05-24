using Microsoft.AspNetCore.Mvc.Rendering;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class TarifaFormVm
{
    public int Id { get; set; }
    public int SedeId { get; set; }
    public int AlojamientoId { get; set; }
    public int TemporadaId { get; set; }
    public int NumeroPersonasMin { get; set; }
    public int NumeroPersonasMax { get; set; }
    public decimal PrecioNoche { get; set; }
    public decimal PrecioPersonaAdicional { get; set; }

    public SelectList Sedes { get; set; } = null!;
    public SelectList Alojamientos { get; set; } = null!;
    public SelectList Temporadas { get; set; } = null!;
}
