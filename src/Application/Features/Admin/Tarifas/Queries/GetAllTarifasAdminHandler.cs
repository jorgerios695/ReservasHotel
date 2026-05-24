using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Results;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Queries;

public class GetAllTarifasAdminHandler : IRequestHandler<GetAllTarifasAdminQuery, PaginatedResult<TarifaAdminDto>>
{
    private readonly IGenericRepository<Tarifa> _tarifaRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public GetAllTarifasAdminHandler(
        IGenericRepository<Tarifa> tarifaRepo,
        IGenericRepository<Sede> sedeRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Temporada> temporadaRepo)
    {
        _tarifaRepo      = tarifaRepo;
        _sedeRepo        = sedeRepo;
        _alojamientoRepo = alojamientoRepo;
        _temporadaRepo   = temporadaRepo;
    }

    public async Task<PaginatedResult<TarifaAdminDto>> Handle(
        GetAllTarifasAdminQuery request, CancellationToken cancellationToken)
    {
        var (tarifas, total) = await _tarifaRepo.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            predicate: request.SedeId.HasValue
                ? t => t.SedeId == request.SedeId.Value
                : null,
            orderBy: q => q.OrderBy(t => t.SedeId).ThenBy(t => t.AlojamientoId).ThenBy(t => t.TemporadaId),
            ct: cancellationToken);

        if (!tarifas.Any())
            return PaginatedResult<TarifaAdminDto>.Empty();

        var sedeIds        = tarifas.Select(t => t.SedeId).Distinct();
        var alojamientoIds = tarifas.Select(t => t.AlojamientoId).Distinct();
        var temporadaIds   = tarifas.Select(t => t.TemporadaId).Distinct();

        var sedes        = await _sedeRepo.GetAllAsync(s => sedeIds.Contains(s.Id), ct: cancellationToken);
        var alojamientos = await _alojamientoRepo.GetAllAsync(a => alojamientoIds.Contains(a.Id), ct: cancellationToken);
        var temporadas   = await _temporadaRepo.GetAllAsync(t => temporadaIds.Contains(t.Id), ct: cancellationToken);

        var dtos = tarifas.Select(t => new TarifaAdminDto
        {
            Id                     = t.Id,
            SedeId                 = t.SedeId,
            NombreSede             = sedes.FirstOrDefault(s => s.Id == t.SedeId)?.Nombre ?? string.Empty,
            AlojamientoId          = t.AlojamientoId,
            NombreAlojamiento      = alojamientos.FirstOrDefault(a => a.Id == t.AlojamientoId)?.Nombre ?? string.Empty,
            TemporadaId            = t.TemporadaId,
            NombreTemporada        = temporadas.FirstOrDefault(tp => tp.Id == t.TemporadaId)?.Nombre ?? string.Empty,
            NumeroPersonasMin      = t.NumeroPersonasMin,
            NumeroPersonasMax      = t.NumeroPersonasMax,
            PrecioNoche            = t.PrecioNoche,
            PrecioPersonaAdicional = t.PrecioPersonaAdicional,
            IsActive               = t.IsActive
        }).ToList();

        return PaginatedResult<TarifaAdminDto>.Create(dtos, total, request.PageNumber, request.PageSize);
    }
}
