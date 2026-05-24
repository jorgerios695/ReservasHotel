using MediatR;
using PruebaTecnica.Application.Features.Admin.Reservas.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Reservas.Queries;

public class GetAllReservasAdminQuery : IRequest<PaginatedResult<ReservaAdminDto>>
{
    public int? Estado { get; set; }
    public int? SedeId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
