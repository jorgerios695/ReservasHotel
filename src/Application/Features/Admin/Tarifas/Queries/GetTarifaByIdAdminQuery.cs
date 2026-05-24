using MediatR;
using PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Queries;

public class GetTarifaByIdAdminQuery : IRequest<TarifaAdminDto>
{
    public int Id { get; set; }
}
