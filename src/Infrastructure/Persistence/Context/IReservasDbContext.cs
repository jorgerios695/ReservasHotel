using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Infrastructure.Persistence.Context;

public interface IReservasDbContext
{
    DbSet<Sede> Sedes { get; }
    DbSet<Alojamiento> Alojamientos { get; }
    DbSet<Habitacion> Habitaciones { get; }
    DbSet<Temporada> Temporadas { get; }
    DbSet<Tarifa> Tarifas { get; }
    DbSet<Reserva> Reservas { get; }
    DbSet<DetalleReserva> DetallesReserva { get; }
    DbSet<LogAcceso> LogsAcceso { get; }
    DbSet<LogReserva> LogsReserva { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
