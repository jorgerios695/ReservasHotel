using System.Collections.Generic;

namespace PruebaTecnica.Core.Entities;

public class Habitacion : EntityBase
{
    public string Nombre { get; set; }
    public int Numero { get; set; }
    public string Descripcion { get; set; }
    public int CapacidadPersonas { get; set; }
    public int AlojamientoId { get; set; }

    public Alojamiento Alojamiento { get; set; }
    public ICollection<DetalleReserva> DetallesReserva { get; set; } = new List<DetalleReserva>();
}
