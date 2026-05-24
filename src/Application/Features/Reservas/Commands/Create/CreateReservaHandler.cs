using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Enums;
using PruebaTecnica.Core.Exceptions;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Create;

public class CreateReservaHandler : IRequestHandler<CreateReservaCommand, Response<ReservaDto>>
{
    private readonly IGenericRepository<Reserva> _reservaRepo;
    private readonly IGenericRepository<DetalleReserva> _detalleRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly IReservaQueryService _queryService;
    private readonly IAuditService _auditService;
    private readonly IEmailService _emailService;

    public CreateReservaHandler(
        IGenericRepository<Reserva> reservaRepo,
        IGenericRepository<DetalleReserva> detalleRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo,
        IReservaQueryService queryService,
        IAuditService auditService,
        IEmailService emailService)
    {
        _reservaRepo     = reservaRepo;
        _detalleRepo     = detalleRepo;
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
        _queryService    = queryService;
        _auditService    = auditService;
        _emailService    = emailService;
    }

    public async Task<Response<ReservaDto>> Handle(CreateReservaCommand request, CancellationToken cancellationToken)
    {
        var alojamiento = await _alojamientoRepo.GetByIdAsync(request.AlojamientoId, cancellationToken);
        if (alojamiento is null || !alojamiento.IsActive)
            throw new NotFoundException("Alojamiento", request.AlojamientoId);

        var numHabitaciones = request.HabitacionIds.Count > 0 ? request.HabitacionIds.Count : 1;

        var calculo = await _queryService.CalcularTarifaAsync(
            alojamiento.SedeId, request.AlojamientoId,
            numHabitaciones, request.NumeroPersonas,
            request.FechaInicio, request.FechaFin);

        if (calculo is null || calculo.Mensaje != "OK")
            throw new AppValidationException("No se encontró tarifa para los parámetros indicados.");

        var reserva = new Reserva
        {
            UsuarioId      = request.UsuarioId,
            AlojamientoId  = request.AlojamientoId,
            FechaInicio    = request.FechaInicio,
            FechaFin       = request.FechaFin,
            NumeroPersonas = request.NumeroPersonas,
            TotalCalculado = calculo.TotalFinal,
            Estado         = EstadoReserva.Pendiente,
            CreatedAt      = DateTime.UtcNow
        };

        await _reservaRepo.AddAsync(reserva, cancellationToken);

        foreach (var habitacionId in request.HabitacionIds)
        {
            await _detalleRepo.AddAsync(new DetalleReserva
            {
                ReservaId    = reserva.Id,
                HabitacionId = habitacionId,
                CreatedAt    = DateTime.UtcNow
            }, cancellationToken);
        }

        var sede = await _sedeRepo.GetByIdAsync(alojamiento.SedeId, cancellationToken);

        var dto = new ReservaDto
        {
            Id                = reserva.Id,
            AlojamientoId     = reserva.AlojamientoId,
            NombreAlojamiento = alojamiento.Nombre,
            NombreSede        = sede?.Nombre ?? string.Empty,
            Ciudad            = sede?.Ciudad ?? string.Empty,
            FechaInicio       = reserva.FechaInicio,
            FechaFin          = reserva.FechaFin,
            NumeroPersonas    = reserva.NumeroPersonas,
            TotalCalculado    = reserva.TotalCalculado,
            Estado            = (int)reserva.Estado,
            EstadoNombre      = reserva.Estado.ToString(),
            CreatedAt         = reserva.CreatedAt
        };

        await _auditService.LogReservaAsync(
            reservaId:      reserva.Id,
            usuarioId:      request.UsuarioId,
            accion:         "Creada",
            estadoAnterior: null,
            estadoNuevo:    (int)EstadoReserva.Pendiente,
            total:          reserva.TotalCalculado,
            ct:             cancellationToken);

        if (!string.IsNullOrEmpty(request.UsuarioEmail))
        {
            try
            {
                await _emailService.SendReservaConfirmacionAsync(
                    request.UsuarioEmail, request.UsuarioNombre,
                    reserva.Id, sede?.Nombre ?? string.Empty, alojamiento.Nombre,
                    reserva.FechaInicio, reserva.FechaFin, reserva.TotalCalculado);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[EMAIL] ⚠️ No se pudo enviar confirmación de reserva #{reserva.Id}: {ex.Message}");
            }
        }

        return Response<ReservaDto>.Ok(dto, "Reserva creada exitosamente.", 201);
    }
}
