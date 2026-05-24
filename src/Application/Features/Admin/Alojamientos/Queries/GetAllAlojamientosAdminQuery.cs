using MediatR;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAllAlojamientosAdminQuery : IRequest<PaginatedResult<AlojamientoAdminDto>>
{
    public int? SedeId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
