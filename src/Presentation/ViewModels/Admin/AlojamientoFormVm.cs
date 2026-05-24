using Microsoft.AspNetCore.Mvc.Rendering;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class AlojamientoFormVm
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int TipoAlojamiento { get; set; }
    public int CapacidadMaxima { get; set; }
    public int SedeId { get; set; }

    public SelectList Sedes { get; set; } = null!;
}
