using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Cancel;

public class CancelReservaCommand : IRequest<Response>
{
    public int ReservaId { get; set; }
    public int UsuarioId { get; set; }
    public string UsuarioEmail { get; set; } = string.Empty;
    public string UsuarioNombre { get; set; } = string.Empty;
}
