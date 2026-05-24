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

namespace PruebaTecnica.Application.Features.Reservas.Commands.Confirm;

public class ConfirmarReservaHandler : IRequestHandler<ConfirmarReservaCommand, Response>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IAuditService _auditService;

    public ConfirmarReservaHandler(IGenericRepository<Reserva> reservaRepo, IAuditService auditService)
    {
        _reservaRepo  = reservaRepo;
        _auditService = auditService;
    }

    public async Task<Response> Handle(ConfirmarReservaCommand request, CancellationToken cancellationToken)
    {
        var reserva = await _reservaRepo.FirstOrDefaultAsync(
            r => r.Id == request.ReservaId && r.IsActive, cancellationToken);

        if (reserva is null)
            throw new NotFoundException("Reserva", request.ReservaId);

        if (reserva.Estado == EstadoReserva.Cancelada)
            throw new ConflictException("No se puede confirmar una reserva cancelada.");

        if (reserva.Estado == EstadoReserva.Confirmada)
            throw new ConflictException("La reserva ya está confirmada.");

        var estadoAnterior = (int)reserva.Estado;

        reserva.Estado    = EstadoReserva.Confirmada;
        reserva.UpdatedAt = DateTime.UtcNow;

        _reservaRepo.Update(reserva);
        _auditService.TrackLogReserva(
            reservaId:      reserva.Id,
            usuarioId:      reserva.UsuarioId,
            accion:         "Confirmada",
            estadoAnterior: estadoAnterior,
            estadoNuevo:    (int)EstadoReserva.Confirmada,
            total:          reserva.TotalCalculado);

        await _reservaRepo.SaveChangesAsync(cancellationToken);

        return Response.Ok("Reserva confirmada correctamente.");
    }
}
