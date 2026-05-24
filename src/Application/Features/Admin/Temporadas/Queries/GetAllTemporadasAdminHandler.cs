using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Temporadas.Queries;

public class GetAllTemporadasAdminHandler : IRequestHandler<GetAllTemporadasAdminQuery, IReadOnlyList<Temporada>>
{
    private readonly IGenericRepository<Temporada> _temporadaRepo;

    public GetAllTemporadasAdminHandler(IGenericRepository<Temporada> temporadaRepo)
    {
        _temporadaRepo = temporadaRepo;
    }

    public async Task<IReadOnlyList<Temporada>> Handle(GetAllTemporadasAdminQuery request, CancellationToken cancellationToken)
    {
        return await _temporadaRepo.GetAllAsync(
            predicate: null,
            orderBy: q => q.OrderBy(t => t.FechaInicio),
            ct: cancellationToken);
    }
}
