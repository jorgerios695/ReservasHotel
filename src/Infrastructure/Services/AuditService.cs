using System;
using System.Threading;
using System.Threading.Tasks;
using PruebaTecnica.Application.Common.Services;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Infrastructure.Persistence.Context;

namespace PruebaTecnica.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly ReservasDbContext _context;

    public AuditService(ReservasDbContext context)
    {
        _context = context;
    }

    public async Task LogAccesoAsync(string email, bool exitoso, string? ip,
        string? userAgent, int? usuarioId, string? motivoFallo = null)
    {
        _context.LogsAcceso.Add(new LogAcceso
        {
            Email       = email,
            Exitoso     = exitoso,
            IpAddress   = ip,
            UserAgent   = userAgent,
            UsuarioId   = usuarioId,
            MotivoFallo = motivoFallo,
            FechaHora   = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    /// <summary>
    /// Agrega el log al contexto sin guardar.
    /// El llamador debe invocar SaveChangesAsync para persistir
    /// junto con otras operaciones en una sola transacción.
    /// </summary>
    public void TrackLogReserva(int reservaId, int usuarioId, string accion,
        int? estadoAnterior, int estadoNuevo, decimal total, string? observacion = null)
    {
        _context.LogsReserva.Add(new LogReserva
        {
            ReservaId      = reservaId,
            UsuarioId      = usuarioId,
            Accion         = accion,
            EstadoAnterior = estadoAnterior,
            EstadoNuevo    = estadoNuevo,
            TotalCalculado = total,
            Observacion    = observacion,
            FechaAccion    = DateTime.UtcNow
        });
    }

    public async Task LogReservaAsync(int reservaId, int usuarioId, string accion,
        int? estadoAnterior, int estadoNuevo, decimal total,
        string? observacion = null, CancellationToken ct = default)
    {
        TrackLogReserva(reservaId, usuarioId, accion, estadoAnterior, estadoNuevo, total, observacion);
        await _context.SaveChangesAsync(ct);
    }
}
