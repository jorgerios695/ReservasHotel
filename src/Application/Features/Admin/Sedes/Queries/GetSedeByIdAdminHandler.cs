using System.Threading;
using System.Threading.Tasks;
using MediatR;
using PruebaTecnica.Application.Common.Interfaces;
using PruebaTecnica.Application.Features.Admin.Sedes.Commands.Update;
using PruebaTecnica.Core.Entities;
using PruebaTecnica.Core.Exceptions;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Queries;

public class GetSedeByIdAdminHandler : IRequestHandler<GetSedeByIdAdminQuery, UpdateSedeCommand>
{
    private readonly IGenericRepository<Sede> _sedeRepo;

    public GetSedeByIdAdminHandler(IGenericRepository<Sede> sedeRepo)
    {
        _sedeRepo = sedeRepo;
    }

    public async Task<UpdateSedeCommand> Handle(
        GetSedeByIdAdminQuery request, CancellationToken cancellationToken)
    {
        var sede = await _sedeRepo.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Sede), request.Id);

        return new UpdateSedeCommand
        {
            Id              = sede.Id,
            Nombre          = sede.Nombre,
            Ciudad          = sede.Ciudad,
            Descripcion     = sede.Descripcion,
            TipoSede        = (int)sede.TipoSede,
            CapacidadMaxima = sede.CapacidadMaxima
        };
    }
}
