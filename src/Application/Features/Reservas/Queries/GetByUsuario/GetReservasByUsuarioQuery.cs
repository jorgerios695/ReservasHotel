using MediatR;
using PruebaTecnica.Application.Features.Reservas.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Reservas.Queries.GetByUsuario;

public class GetReservasByUsuarioQuery : IRequest<PaginatedResult<ReservaDto>>
{
    public int UsuarioId   { get; set; }
    public int PageNumber  { get; set; } = 1;
    public int PageSize    { get; set; } = 10;
}
