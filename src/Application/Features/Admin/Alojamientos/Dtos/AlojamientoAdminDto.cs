namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;

public class AlojamientoAdminDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int TipoAlojamiento { get; set; }
    public int CapacidadMaxima { get; set; }
    public int SedeId { get; set; }
    public string NombreSede { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
