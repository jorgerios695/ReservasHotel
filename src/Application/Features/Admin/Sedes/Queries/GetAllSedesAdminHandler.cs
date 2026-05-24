using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Core.Entities;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Queries;

public class GetAllSedesAdminHandler : IRequestHandler<GetAllSedesAdminQuery, IReadOnlyList<Sede>>
{
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetAllSedesAdminHandler(IGenericRepository<Sede> sedeRepo)
    {
        _sedeRepo = sedeRepo;
    }

    public async Task<IReadOnlyList<Sede>> Handle(GetAllSedesAdminQuery request, CancellationToken cancellationToken)
    {
        return await _sedeRepo.GetAllAsync(
            predicate: null,
            orderBy: q => q.OrderBy(s => s.Nombre),
            ct: cancellationToken);
    }
}
