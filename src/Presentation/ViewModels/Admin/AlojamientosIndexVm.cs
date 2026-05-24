using System.Collections.Generic;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Presentation.ViewModels.Admin;

public class AlojamientosIndexVm
{
    public PaginatedResult<AlojamientoAdminDto> Paginado { get; set; } = null!;
    public IReadOnlyList<Sede> Sedes { get; set; } = new List<Sede>();
    public int? SedeId { get; set; }
    public int PageSize { get; set; } = 10;
}
