using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Alojamientos.Dtos;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Application.Features.Admin.Alojamientos.Queries;

public class GetAlojamientoByIdAdminHandler
    : IRequestHandler<GetAlojamientoByIdAdminQuery, AlojamientoAdminDto>
{
    private readonly IGenericRepository<Alojamiento> _alojamientoRepo;
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetAlojamientoByIdAdminHandler(
        IGenericRepository<Alojamiento> alojamientoRepo,
        IGenericRepository<Sede> sedeRepo)
    {
        _alojamientoRepo = alojamientoRepo;
        _sedeRepo        = sedeRepo;
    }

    public async Task<AlojamientoAdminDto> Handle(
        GetAlojamientoByIdAdminQuery request, CancellationToken cancellationToken)
    {
        var a = await _alojamientoRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Alojamiento), request.Id);

        var sede = await _sedeRepo.GetByIdAsync(a.SedeId, cancellationToken);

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
    }
}
