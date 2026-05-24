using System;
using System.Collections.Generic;
using PruebaTecnica.Core.Enums;

namespace PruebaTecnica.Core.Entities;

public class Reserva : EntityBase
{
    public int UsuarioId { get; set; }
    public int AlojamientoId { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public int NumeroPersonas { get; set; }
    public decimal TotalCalculado { get; set; }
    public EstadoReserva Estado { get; set; }

    public AppUser Usuario { get; set; }
    public Alojamiento Alojamiento { get; set; }
    public ICollection<DetalleReserva> Detalles { get; set; } = new List<DetalleReserva>();
}
