using System.Collections.Generic;
using PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class TarifasIndexVm
{
    public PaginatedResult<TarifaAdminDto> Paginado { get; set; } = null!;
    public IReadOnlyList<Sede> Sedes { get; set; } = new List<Sede>();
    public int? SedeId { get; set; }
    public int PageSize { get; set; } = 10;
}
