using MediatR;
using PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Queries;

public class GetAllTarifasAdminQuery : IRequest<PaginatedResult<TarifaAdminDto>>
{
    public int? SedeId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
