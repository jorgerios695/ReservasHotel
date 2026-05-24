using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Cancel;

public class CancelReservaHandler : IRequestHandler<CancelReservaCommand, Response>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly IAuditService _auditService;
    private readonly IEmailService _emailService;

    public CancelReservaHandler(
        IGenericRepository<Reserva> reservaRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo,
        IAuditService auditService,
        IEmailService emailService)
    {
        _reservaRepo     = reservaRepo;
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
        _auditService    = auditService;
        _emailService    = emailService;
    }

    public async Task<Response> Handle(CancelReservaCommand request, CancellationToken cancellationToken)
    {
        var reserva = await _reservaRepo.FirstOrDefaultAsync(
            r => r.Id == request.ReservaId && r.IsActive, cancellationToken);

        if (reserva is null)
            throw new NotFoundException("Reserva", request.ReservaId);

        if (reserva.UsuarioId != request.UsuarioId)
            throw new ForbiddenException("No tiene permiso para cancelar esta reserva.");

        if (reserva.Estado == EstadoReserva.Cancelada)
            throw new ConflictException("La reserva ya está cancelada.");

        var estadoAnterior = (int)reserva.Estado;

        reserva.Estado    = EstadoReserva.Cancelada;
        reserva.UpdatedAt = DateTime.UtcNow;

        _reservaRepo.Update(reserva);
        _auditService.TrackLogReserva(
            reservaId:      reserva.Id,
            usuarioId:      request.UsuarioId,
            accion:         "Cancelada",
            estadoAnterior: estadoAnterior,
            estadoNuevo:    (int)EstadoReserva.Cancelada,
            total:          reserva.TotalCalculado);

        await _reservaRepo.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrEmpty(request.UsuarioEmail))
        {
            try
            {
                var alojamiento = await _alojamientoRepo.GetByIdAsync(reserva.AlojamientoId, cancellationToken);
                var sede        = alojamiento is not null
                    ? await _sedeRepo.GetByIdAsync(alojamiento.SedeId, cancellationToken)
                    : null;

                await _emailService.SendReservaCancelacionAsync(
                    request.UsuarioEmail, request.UsuarioNombre,
                    reserva.Id, sede?.Nombre ?? string.Empty, alojamiento?.Nombre ?? string.Empty,
                    reserva.FechaInicio, reserva.FechaFin, reserva.TotalCalculado);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL] ⚠️ No se pudo enviar notificación de cancelación reserva #{reserva.Id}: {ex.Message}");
            }
        }

        return Response.Ok("Reserva cancelada correctamente.");
    }
}
