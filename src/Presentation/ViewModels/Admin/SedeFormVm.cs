namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class SedeFormVm
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int TipoSede { get; set; }
    public int CapacidadMaxima { get; set; }
}
