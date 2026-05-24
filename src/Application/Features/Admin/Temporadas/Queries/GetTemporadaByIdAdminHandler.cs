using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Temporadas.Commands.Update;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Queries;

public class GetTemporadaByIdAdminHandler : IRequestHandler<GetTemporadaByIdAdminQuery, UpdateTemporadaCommand>
{
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public GetTemporadaByIdAdminHandler(IGenericRepository<Temporada> temporadaRepo)
    {
        _temporadaRepo = temporadaRepo;
    }

    public async Task<UpdateTemporadaCommand> Handle(
        GetTemporadaByIdAdminQuery request, CancellationToken cancellationToken)
    {
        var t = await _temporadaRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Temporada), request.Id);

        return new UpdateTemporadaCommand
        {
            Id         = t.Id,
            Nombre     = t.Nombre,
            Tipo       = (int)t.Tipo,
            FechaInicio = t.FechaInicio,
            FechaFin   = t.FechaFin
        };
    }
}
