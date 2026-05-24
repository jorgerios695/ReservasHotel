using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Tarifas.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Application.Features.Admin.Tarifas.Queries;

public class GetTarifaByIdAdminHandler : IRequestHandler<GetTarifaByIdAdminQuery, TarifaAdminDto>
{
    private readonly IGenericRepository<Tarifa>       _tarifaRepo;
    private readonly IGenericRepository<Sede>         _sedeRepo;
    private readonly IGenericRepository<Alojamiento>  _alojamientoRepo;
    private readonly IGenericRepository<Temporada>    _temporadaRepo;

    public GetTarifaByIdAdminHandler(
        IGenericRepository<Tarifa>      tarifaRepo,
        IGenericRepository<Sede>        sedeRepo,
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Temporada>   temporadaRepo)
    {
        _tarifaRepo      = tarifaRepo;
        _sedeRepo        = sedeRepo;
        _alojamientoRepo = alojamientoRepo;
        _temporadaRepo   = temporadaRepo;
    }

    public async Task<TarifaAdminDto> Handle(
        GetTarifaByIdAdminQuery request, CancellationToken cancellationToken)
    {
        var t = await _tarifaRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Tarifa), request.Id);

        var sede        = await _sedeRepo.GetByIdAsync(t.SedeId, cancellationToken);
        var alojamiento = await _alojamientoRepo.GetByIdAsync(t.AlojamientoId, cancellationToken);
        var temporada   = await _temporadaRepo.GetByIdAsync(t.TemporadaId, cancellationToken);

        return new TarifaAdminDto
        {
            Id                     = t.Id,
            SedeId                 = t.SedeId,
            NombreSede             = sede?.Nombre ?? string.Empty,
            AlojamientoId          = t.AlojamientoId,
            NombreAlojamiento      = alojamiento?.Nombre ?? string.Empty,
            TemporadaId            = t.TemporadaId,
            NombreTemporada        = temporada?.Nombre ?? string.Empty,
            NumeroPersonasMin      = t.NumeroPersonasMin,
            NumeroPersonasMax      = t.NumeroPersonasMax,
            PrecioNoche            = t.PrecioNoche,
            PrecioPersonaAdicional = t.PrecioPersonaAdicional,
            IsActive               = t.IsActive
        };
    }
}
