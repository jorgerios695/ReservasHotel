using System.Threading;
using System.Threading.Tasks;

namespace PruebaTecnica.Application.Common.Services;

public interface IAuditService
{
    Task LogAccesoAsync(string email, bool exitoso, string? ip, string? userAgent,
        int? usuarioId, string? motivoFallo = null);

    /// <summary>
    /// Registra el log en el contexto sin guardar — el llamador controla SaveChanges.
    /// Permite agrupar con otras operaciones en una sola transacción.
    /// </summary>
    void TrackLogReserva(int reservaId, int usuarioId, string accion,
        int? estadoAnterior, int estadoNuevo, decimal total, string? observacion = null);

    Task LogReservaAsync(int reservaId, int usuarioId, string accion,
        int? estadoAnterior, int estadoNuevo, decimal total,
        string? observacion = null, CancellationToken ct = default);
}
