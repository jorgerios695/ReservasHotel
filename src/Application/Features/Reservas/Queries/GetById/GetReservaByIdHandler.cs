using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Queries.GetById;

public class GetReservaByIdHandler : IRequestHandler<GetReservaByIdQuery, Response<ReservaDto>>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IGenericRepository<DetalleReserva> _detalleRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetReservaByIdHandler(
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

    public async Task<Response<ReservaDto>> Handle(GetReservaByIdQuery request, CancellationToken cancellationToken)
    {
        var reserva = await _reservaRepo.FirstOrDefaultAsync(
            r => r.Id == request.Id && r.IsActive, cancellationToken);

        if (reserva is null)
            throw new NotFoundException("Reserva", request.Id);

        if (reserva.UsuarioId != request.UsuarioId)
            throw new ForbiddenException("No tiene acceso a esta reserva.");

        var alojamiento = await _alojamientoRepo.GetByIdAsync(reserva.AlojamientoId, cancellationToken);
        var sede        = alojamiento is not null
            ? await _sedeRepo.GetByIdAsync(alojamiento.SedeId, cancellationToken)
            : null;

        var detalles = await _detalleRepo.GetAllAsync(
            d => d.ReservaId == reserva.Id, ct: cancellationToken);

        var dto = new ReservaDto
        {
            Id                = reserva.Id,
            AlojamientoId     = reserva.AlojamientoId,
            NombreAlojamiento = alojamiento?.Nombre ?? string.Empty,
            NombreSede        = sede?.Nombre ?? string.Empty,
            Ciudad            = sede?.Ciudad ?? string.Empty,
            FechaInicio       = reserva.FechaInicio,
            FechaFin          = reserva.FechaFin,
            NumeroPersonas    = reserva.NumeroPersonas,
            TotalCalculado    = reserva.TotalCalculado,
            Estado            = (int)reserva.Estado,
            EstadoNombre      = reserva.Estado.ToString(),
            CreatedAt         = reserva.CreatedAt,
            Detalles          = detalles.Select(d => new DetalleReservaDto
            {
                HabitacionId = d.HabitacionId
            }).ToList()
        };

        return Response<ReservaDto>.Ok(dto);
    }
}
