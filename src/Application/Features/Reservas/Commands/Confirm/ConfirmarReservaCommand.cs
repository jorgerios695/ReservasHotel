using MediatR;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Commands.Confirm;

public class ConfirmarReservaCommand : IRequest<Response>
{
    public int ReservaId { get; set; }
}
