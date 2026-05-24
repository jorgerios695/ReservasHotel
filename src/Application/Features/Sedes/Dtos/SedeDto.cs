using System.Collections.Generic;

namespace PruebaTecnica.Application.Features.Sedes.Dtos;

public class SedeDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int TipoSede { get; set; }
    public int CapacidadMaxima { get; set; }
    public List<AlojamientoDto> Alojamientos { get; set; } = new();
}

public class AlojamientoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Numero { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int TipoAlojamiento { get; set; }
    public int CapacidadMaxima { get; set; }
    public int SedeId { get; set; }
}
