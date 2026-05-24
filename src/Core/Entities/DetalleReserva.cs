namespace PruebaTecnica.Core.Entities;

public class DetalleReserva : EntityBase
{
    public int ReservaId { get; set; }
    public int HabitacionId { get; set; }

    public Reserva Reserva { get; set; }
    public Habitacion Habitacion { get; set; }
}
