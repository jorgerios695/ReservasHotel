using MediatR;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Queries.GetById;

public class GetReservaByIdQuery : IRequest<Response<ReservaDto>>
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
}
