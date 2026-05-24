using MediatR;
using PruebaTecnica.Application.Features.Admin.Sedes.Commands.Update;

namespace PruebaTecnica.Application.Features.Admin.Sedes.Queries;

public class GetSedeByIdAdminQuery : IRequest<UpdateSedeCommand>
{
    public int Id { get; set; }
}
