using System;

namespace PruebaTecnica.Core.Entities;

public class LogAcceso : IEntity
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public bool Exitoso { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    public int? UsuarioId { get; set; }
    public string? MotivoFallo { get; set; }
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
}
