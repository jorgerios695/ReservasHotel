using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAllAlojamientosAdminHandler
    : IRequestHandler<GetAllAlojamientosAdminQuery, PaginatedResult<AlojamientoAdminDto>>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetAllAlojamientosAdminHandler(
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo)
    {
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
    }

    public async Task<PaginatedResult<AlojamientoAdminDto>> Handle(
        GetAllAlojamientosAdminQuery request, CancellationToken cancellationToken)
    {
        var (alojamientos, total) = await _alojamientoRepo.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            predicate: request.SedeId.HasValue
                ? a => a.SedeId == request.SedeId.Value
                : null,
            orderBy: q => q.OrderBy(a => a.SedeId).ThenBy(a => a.Numero),
            ct: cancellationToken);

        if (!alojamientos.Any())
            return PaginatedResult<AlojamientoAdminDto>.Empty();

        var sedeIds = alojamientos.Select(a => a.SedeId).Distinct();
        var sedes   = await _sedeRepo.GetAllAsync(s => sedeIds.Contains(s.Id), ct: cancellationToken);

        var dtos = alojamientos.Select(a =>
        {
            var sede = sedes.FirstOrDefault(s => s.Id == a.SedeId);
            return new AlojamientoAdminDto
            {
                Id              = a.Id,
                Nombre          = a.Nombre,
                Numero          = a.Numero,
                Descripcion     = a.Descripcion,
                TipoAlojamiento = (int)a.TipoAlojamiento,
                CapacidadMaxima = a.CapacidadMaxima,
                SedeId          = a.SedeId,
                NombreSede      = sede?.Nombre ?? string.Empty,
                IsActive        = a.IsActive
            };
        }).ToList();

        return PaginatedResult<AlojamientoAdminDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
