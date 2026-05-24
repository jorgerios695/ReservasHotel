using System.Collections.Generic;
using PruebaTecnica.Application.Features.Admin.Reservas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class ReservasAdminIndexVm
{
    public PaginatedResult<ReservaAdminDto> Paginado { get; set; } = null!;
    public IReadOnlyList<Sede> Sedes { get; set; } = new List<Sede>();
    public int? Estado { get; set; }
    public int? SedeId { get; set; }
    public int PageSize { get; set; } = 10;
}
