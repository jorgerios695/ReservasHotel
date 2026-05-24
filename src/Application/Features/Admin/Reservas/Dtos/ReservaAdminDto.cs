using System;

namespace PruebaTecnica.Application.Features.Admin.Reservas.Dtos;

public class ReservaAdminDto
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string EmailUsuario { get; set; } = string.Empty;
    public string NombreSede { get; set; } = string.Empty;
    public string NombreAlojamiento { get; set; } = string.Empty;
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
    public decimal Total { get; set; }
    public int Estado { get; set; }
    public string EstadoNombre { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
