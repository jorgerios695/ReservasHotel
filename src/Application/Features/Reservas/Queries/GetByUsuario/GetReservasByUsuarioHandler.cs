using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Queries.GetByUsuario;

public class GetReservasByUsuarioHandler
    : IRequestHandler<GetReservasByUsuarioQuery, PaginatedResult<ReservaDto>>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IGenericRepository<DetalleReserva> _detalleRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetReservasByUsuarioHandler(
        IGenericRepository<Reserva> reservaRepo,
        IGenericRepository<DetalleReserva> detalleRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo)
    {
        _reservaRepo     = reservaRepo;
        _detalleRepo     = detalleRepo;
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
    }

    public async Task<PaginatedResult<ReservaDto>> Handle(
        GetReservasByUsuarioQuery request, CancellationToken cancellationToken)
    {
        var (reservas, total) = await _reservaRepo.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            r => r.UsuarioId == request.UsuarioId && r.IsActive,
            o => o.OrderByDescending(r => r.CreatedAt),
            cancellationToken);

        if (!reservas.Any())
            return PaginatedResult<ReservaDto>.Empty();

        var alojamientoIds = reservas.Select(r => r.AlojamientoId).Distinct();
        var alojamientos   = await _alojamientoRepo.GetAllAsync(a => alojamientoIds.Contains(a.Id), ct: cancellationToken);
        var sedeIds        = alojamientos.Select(a => a.SedeId).Distinct();
        var sedes          = await _sedeRepo.GetAllAsync(s => sedeIds.Contains(s.Id), ct: cancellationToken);
        var reservaIds     = reservas.Select(r => r.Id).ToList();
        var detalles       = await _detalleRepo.GetAllAsync(d => reservaIds.Contains(d.ReservaId), ct: cancellationToken);

        var dtos = reservas.Select(r =>
        {
            var alojamiento = alojamientos.FirstOrDefault(a => a.Id == r.AlojamientoId);
            var sede        = sedes.FirstOrDefault(s => s.Id == alojamiento?.SedeId);

            return new ReservaDto
            {
                Id                = r.Id,
                AlojamientoId     = r.AlojamientoId,
                NombreAlojamiento = alojamiento?.Nombre ?? string.Empty,
                NombreSede        = sede?.Nombre ?? string.Empty,
                Ciudad            = sede?.Ciudad ?? string.Empty,
                FechaInicio       = r.FechaInicio,
                FechaFin          = r.FechaFin,
                NumeroPersonas    = r.NumeroPersonas,
                TotalCalculado    = r.TotalCalculado,
                Estado            = (int)r.Estado,
                EstadoNombre      = r.Estado.ToString(),
                CreatedAt         = r.CreatedAt,
                Detalles          = detalles
                    .Where(d => d.ReservaId == r.Id)
                    .Select(d => new DetalleReservaDto { HabitacionId = d.HabitacionId })
                    .ToList()
            };
        }).ToList();

        return PaginatedResult<ReservaDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
