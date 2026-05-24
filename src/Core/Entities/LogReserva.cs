using System;

namespace PruebaTecnica.Core.Entities;

public class LogReserva : IEntity
{
    public int Id { get; set; }
    public int ReservaId { get; set; }
    public int UsuarioId { get; set; }
    public string Accion { get; set; } = string.Empty;
    public int? EstadoAnterior { get; set; }
    public int EstadoNuevo { get; set; }
    public decimal TotalCalculado { get; set; }
    public string? Observacion { get; set; }
    public DateTime FechaAccion { get; set; } = DateTime.UtcNow;

    public Reserva? Reserva { get; set; }
}
