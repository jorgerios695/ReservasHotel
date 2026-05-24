using System.Collections.Generic;
using PruebaTecnica.Core.Enums;

namespace PruebaTecnica.Core.Entities;

public class Alojamiento : EntityBase
{
    public string Nombre { get; set; }
    public int Numero { get; set; }
    public string Descripcion { get; set; }
    public TipoAlojamiento TipoAlojamiento { get; set; }
    public int CapacidadMaxima { get; set; }
    public int SedeId { get; set; }

    public Sede Sede { get; set; }
    public ICollection<Habitacion> Habitaciones { get; set; } = new List<Habitacion>();
    public ICollection<Tarifa> Tarifas { get; set; } = new List<Tarifa>();
    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
