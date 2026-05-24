using MediatR;
using PruebaTecnica.Application.Features.Admin.Auditorias.Dtos;

namespace PruebaTecnica.Application.Features.Admin.Auditorias.Queries;

public class GetAuditoriasAdminQuery : IRequest<AuditoriasResultDto>
{
    public string Tab { get; set; } = "accesos";
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? Exitoso { get; set; }
    public string? Accion { get; set; }
}
